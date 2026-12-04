# OPENMP

## unit 1

+ Concurrency vs. Parallelism
  + Concurrency(并发):A condition of a system,logically active at one time
  + Parallelism(并行):actually active at one time

![image-20250302110905319](C:\Users\86155\AppData\Roaming\Typora\typora-user-images\image-20250302110905319.png)

并行parallel是并发concurrency的一个子集

![image-20250302110921479](C:\Users\86155\AppData\Roaming\Typora\typora-user-images\image-20250302110921479.png)

+ Concurrent vs. Parallel applications
  + Concurrent application:
    +  An application ,logically execute simultaneously,due to the semantics of the application.
    + The problem is fundamentally concurrent. 
  + Parallel applications: 
    + actually execute simultaneously, in order to complete a problem in less time.
    + 问题本身并不需要并发，可以按顺序完成。

### use openmp

```c++
#include<omp.h>

//使用gcc编译器
gcc -fopenmp hello.cpp

dexport OMP_NUM_THREASS=4
```

```cpp
#pragma omp parallel:告诉程序有一堆线程

in ID=omp_get_thread_num()：获取线程ID
```

+ 共享内存计算机：由共享地址空间的多个处理元素组成的计算机

![image-20250302161106846](C:\Users\86155\AppData\Roaming\Typora\typora-user-images\image-20250302161106846.png)

+ Process
  +  an instance of a program execution;The execution context of a running program.
  + 通过分割栈stack得到多个线程threads
    + 每个线程都有自己的堆栈块，并维护自己的程序指针和寄存器集；线程共享text,data,heap。所有线程共享一个进程。
    + 正是因为线程共享text,data,heap，所以线程直接的切换非常cheap，Shared memory Computers很多都是基于线程的

![image-20250302161906495](C:\Users\86155\AppData\Roaming\Typora\typora-user-images\image-20250302161906495.png)

### multi-threaded "Hello world":

![image-20250302162803574](C:\Users\86155\AppData\Roaming\Typora\typora-user-images\image-20250302162803574.png)

![image-20250302162401177](C:\Users\86155\AppData\Roaming\Typora\typora-user-images\image-20250302162401177.png)

## Unit 2 The core features of OpenMP

+ Fork-Join Parallelism:openmp使用的模型
  + 主线程，多个分支线程，可嵌套

![image-20250302164634177](C:\Users\86155\AppData\Roaming\Typora\typora-user-images\image-20250302164634177.png)

```c++
omp_set_num_threads(4):请求线程数

之后通过#pragma omp parallel引入线程结构块
    结构块内的都是线程私有的，在栈上；
    结构块之外的在堆上，是公有的。
```

### exercise 2:pi

pay attention to :线程数，ID，循环控制索引，循环中心的双精度值。在并行区域声明。

```cpp
#include <omp.h> 

static long num_steps = 100000;  // 计算 Pi 时的总迭代步数
#define NUM_THREADS 2  // 设置使用的线程数，这里为 2


void main() {
    int i, nthreads;  // 定义变量 i 和 nthreads
    double pi, sum[NUM_THREADS];  // pi 用于存储最终计算结果，sum 数组用于存储每个线程的部分和
    double step = 1.0 / (double)num_steps;  // 计算每步的步长，1.0 除以总步数

    omp_set_num_threads(NUM_THREADS);  // 设置 OpenMP 使用的线程数为 NUM_THREADS

    // 并行区域开始
    #pragma omp parallel
    {
        int i, id, nthreads;  // 每个线程内的局部变量
        double x;  // 用于计算 x 值

        // 获取当前线程的 ID 和线程总数
        id = omp_get_thread_num();  // 获取当前线程编号
        nthreads = omp_get_num_threads();  // 获取并行区域中总共使用的线程数

        // 只有线程编号为 0 的线程才会执行下面的代码
        // 确保只有一个线程修改 nthreads 的值
        if (id == 0) nthreads = nthreads;

        // 每个线程独立计算自己负责的部分
        for (i = id, sum[id] = 0.0; i < num_steps; i = i + nthreads) {
            x = (i + 0.5) * step;  // 计算当前步的 x 值
            sum[id] += 4.0 / (1.0 + x * x);  // 蒙特卡洛方法计算部分和
        }
    }
    
    // 计算最终的 Pi 值，将所有线程的计算结果合并
    for (i = 0, pi = 0.0; i < nthreads; i++) {
        pi += sum[i] * step;  // 将每个线程的部分和乘以步长后相加
    }

    printf("Pi is approximately: %f\n", pi);  
}

```



![image-20250302193058653](C:\Users\86155\AppData\Roaming\Typora\typora-user-images\image-20250302193058653.png)

+ SPMD ( (Single Program Multiple Data) )
  + run the same program on P processing 
  + 在一组人物之间进行选择并管理任何共享数据结构
+  False Sharing
  + **定义**：当多个线程试图访问位于同一缓存行中的数据元素时，尽管这些数据元素可能是独立的（例如不同的数组元素），但由于它们共享同一缓存行，它们的更新会导致缓存行在各个线程之间反复交换，从而影响程序性能。
  + 原因：**内存布局问题**：数组元素是连续存储在内存中的，因此这些数组元素可能会被多个线程共享同一个缓存行。当线程更新这些数组元素时，会导致缓存行在处理器缓存之间频繁地“来回传递”，从而消耗大量的时间和带宽，导致程序的扩展性差。
  + **解决方法：**
    - **填充数组（Padding）**：通过“填充”数组元素，使得每个元素占据独立的缓存行，从而避免不同线程更新同一缓存行。这样，不同线程更新不同的缓存行，不会发生缓存行的“交换”。
  + **False sharing** 会发生多个线程频繁操作共享缓存行而导致并行程序性能下降，尤其是在使用共享缓存的多核系统中。通过调整数据的布局（如添加填充），可以减少缓存行的冲突，进而改善程序的扩展性和性能。

> 左侧图示显示了线程 0 和线程 1 都在访问数组 `Sum[0]`，而右侧图示显示线程 2 和线程 3 正在访问数组 `Sum[2]`。由于这些元素位于相同的缓存行中，因此多个线程对它们的访问导致了缓存行的频繁交换，这就是所谓的“false sharing”。

![image-20250304153710526](C:\Users\86155\AppData\Roaming\Typora\typora-user-images\image-20250304153710526.png)

### Example: eliminate false sharing

通过将数组 `sum` 的每个元素“填充”到不同的缓存行中，保证每个线程的计算操作不会相互干扰。

具体做法是为每个 `sum` 数组的元素增加额外的空间，使得每个线程操作的数据位于不同的缓存行内，从而消除 false sharing。

> + `sum[NUM_THREADS][PAD]`：这里的 `PAD` 是填充因子。假设每个缓存行大小为 64 字节，而每个 `double` 类型占 8 字节，因此每个线程在 `sum` 数组中占据 8 个位置，以确保线程之间操作的元素不再共享同一个缓存行，从而避免 false sharing。
> + **填充的作用**：通过为数组元素增加额外的空间，使得每个线程访问的数据位于不同的缓存行，减少了不同线程之间对相同缓存行的访问，从而消除了 false sharing 的问题。

```cpp
#include <omp.h>

static long num_steps = 100000;  
// 假设 L1 缓存行大小为 64 字节，每个线程填充 8 个元素来防止false sharing
#define PAD 8  
#define NUM_THREADS 2  // 使用的线程数为 2

void main() {
    int i, nthreads;
     // 数组sum用来存储每个线程的部分和，每个sum数组的元素之间有填充，防止 false sharing
    double pi, sum[NUM_THREADS][PAD]; 
    double step = 1.0 / (double)num_steps;  // 计算每步的步长
    
    omp_set_num_threads(NUM_THREADS);
    #pragma omp parallel
    {
        int i, id, nthreads;
        double x;
        id = omp_get_thread_num(); 
        nthreads = omp_get_num_threads(); 
        
        // 每个线程负责计算自己的一部分
        for (i = id, sum[id][0] = 0.0; i < num_steps; i = i + nthreads) {
            x = (i + 0.5) * step;
            sum[id][0] += 4.0 / (1.0 + x * x); 
        }
    }
    // 合并每个线程的结果
    for (i = 0, pi = 0.0; i < nthreads; i++) {
        pi += sum[i][0] * step;
    }
}

```

### models

1. shared models
2. two cache_models
3. distributed memories

