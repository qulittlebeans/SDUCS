#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <time.h>
#include <immintrin.h>  // AVX2指令集头文件
#include <stdint.h>
#include <math.h>       // 添加数学库头文件，修复fabs错误

// 矩阵维度
#define N 1024
#define NUM_A_MATRICES 16

// 矩阵结构定义
typedef struct {
    float *data;    // 矩阵数据（一维数组存储）
    int rows;       // 行数
    int cols;       // 列数
} Matrix;

// 对齐的内存分配函数（跨平台兼容）
void* aligned_malloc(size_t size, size_t alignment) {
#ifdef _WIN32
    // Windows使用_aligned_malloc
    return _aligned_malloc(size, alignment);
#else
    // Linux/macOS使用aligned_alloc
    return aligned_alloc(alignment, size);
#endif
}

// 对齐的内存释放函数（跨平台兼容）
void aligned_free(void* ptr) {
#ifdef _WIN32
    _aligned_free(ptr);
#else
    free(ptr);
#endif
}

// 读取矩阵函数
Matrix read_matrix_from_file(const char *filename) {
    FILE *file = fopen(filename, "r");
    if (!file) {
        printf("cann't open the file: %s\n", filename);
        exit(1);
    }
    
    Matrix mat;
    mat.rows = N;
    mat.cols = N;
    // 使用对齐的内存分配，32字节对齐便于AVX2
    mat.data = (float*)aligned_malloc(N * N * sizeof(float), 32);
    if (!mat.data) {
        printf("neicunfenpei shibai: %s\n", filename);
        exit(1);
    }
    
    for (int i = 0; i < N * N; i++) {
        if (fscanf(file, "%f", &mat.data[i]) != 1) {
            printf("error: %s\n", filename);
            aligned_free(mat.data);
            exit(1);
        }
    }
    
    fclose(file);
    return mat;
}

// 方法1：朴素矩阵乘法
void matrix_multiply_naive(Matrix *A, Matrix *B, Matrix *C) {
    for (int i = 0; i < N; i++) {
        for (int j = 0; j < N; j++) {
            float sum = 0.0f;
            for (int k = 0; k < N; k++) {
                sum += A->data[i * N + k] * B->data[k * N + j];
            }
            C->data[i * N + j] = sum;
        }
    }
}

// 转置矩阵函数
Matrix transpose_matrix(Matrix *mat) {
    Matrix transposed;
    transposed.rows = mat->cols;
    transposed.cols = mat->rows;
    transposed.data = (float*)aligned_malloc(N * N * sizeof(float), 32);
    if (!transposed.data) {
        printf("error\n");
        exit(1);
    }
    
    for (int i = 0; i < N; i++) {
        for (int j = 0; j < N; j++) {
            transposed.data[j * N + i] = mat->data[i * N + j];
        }
    }
    
    return transposed;
}

// 方法2：转置B后的矩阵乘法
void matrix_multiply_transposed(Matrix *A, Matrix *B_transposed, Matrix *C) {
    for (int i = 0; i < N; i++) {
        for (int j = 0; j < N; j++) {
            float sum = 0.0f;
            for (int k = 0; k < N; k++) {
                sum += A->data[i * N + k] * B_transposed->data[j * N + k];
            }
            C->data[i * N + j] = sum;
        }
    }
}

// 方法3：使用AVX2的矩阵乘法（B已转置）
void matrix_multiply_avx2(Matrix *A, Matrix *B_transposed, Matrix *C) {
    // AVX2可以一次处理8个单精度浮点数
    for (int i = 0; i < N; i++) {
        for (int j = 0; j < N; j++) {
            // 初始化8个累加器为0
            __m256 sum_vec = _mm256_setzero_ps();
            
            // 每次处理8个元素
            int k;
            for (k = 0; k <= N - 8; k += 8) {
                // 加载A的8个元素（确保32字节对齐）
                __m256 a_vec = _mm256_load_ps(&A->data[i * N + k]);
                // 加载B转置的8个元素
                __m256 b_vec = _mm256_load_ps(&B_transposed->data[j * N + k]);
                // 乘积累加: a_vec * b_vec + sum_vec
                sum_vec = _mm256_fmadd_ps(a_vec, b_vec, sum_vec);
            }
            
            // 水平求和8个浮点数
            float sum = 0.0f;
            float temp[8] __attribute__((aligned(32)));  // 对齐到32字节
            _mm256_store_ps(temp, sum_vec);
            for (int t = 0; t < 8; t++) {
                sum += temp[t];
            }
            
            // 处理剩余的不足8个元素
            for (; k < N; k++) {
                sum += A->data[i * N + k] * B_transposed->data[j * N + k];
            }
            
            C->data[i * N + j] = sum;
        }
    }
}

// 计算K值（所有C矩阵元素的和）
double compute_K(Matrix *C_matrices) {
    double K = 0.0;
    for (int m = 0; m < NUM_A_MATRICES; m++) {
        for (int i = 0; i < N * N; i++) {
            K += C_matrices[m].data[i];
        }
    }
    return K;
}

// 释放矩阵内存
void free_matrix(Matrix *mat) {
    if (mat && mat->data) {
        aligned_free(mat->data);
        mat->data = NULL;
    }
}

int main() {
    // 计时变量
    clock_t start, end;
    double cpu_time_used;
    
    printf("reading data...\n");
    
    // 读取16个A矩阵
    Matrix A_matrices[NUM_A_MATRICES];
    for (int i = 0; i < NUM_A_MATRICES; i++) {
        char filename[50];
        if (i < 9) {
            sprintf(filename, "A%d.txt", i + 1);
        } else {
            sprintf(filename, "A%d.txt", i + 1);
        }
        printf("read %s...\n", filename);
        A_matrices[i] = read_matrix_from_file(filename);
    }
    
    // 读取B矩阵
    printf("read B.txt...\n");
    Matrix B = read_matrix_from_file("B.txt");
    
    // 为结果矩阵C分配内存
    Matrix C_matrices[NUM_A_MATRICES];
    for (int i = 0; i < NUM_A_MATRICES; i++) {
        C_matrices[i].rows = N;
        C_matrices[i].cols = N;
        C_matrices[i].data = (float*)aligned_malloc(N * N * sizeof(float), 32);
        if (!C_matrices[i].data) {
            printf("fail\n");
            exit(1);
        }
    }
    
    printf("\n===1.pusuchengfa===\n");
    start = clock();
    
    // 计算16个C矩阵
    for (int m = 0; m < NUM_A_MATRICES; m++) {
        matrix_multiply_naive(&A_matrices[m], &B, &C_matrices[m]);
    }
    
    end = clock();
    cpu_time_used = ((double)(end - start)) / CLOCKS_PER_SEC;
    printf("time: %.4f s\n", cpu_time_used);
    
    // 计算K值
    double K1 = compute_K(C_matrices);
    printf("K : %.6f\n", K1);
    
    printf("\n=== 2.zhuanzhiB ===\n");
    start = clock();
    
    // 转置B矩阵
    Matrix B_transposed = transpose_matrix(&B);
    
    // 重新计算16个C矩阵
    for (int m = 0; m < NUM_A_MATRICES; m++) {
        matrix_multiply_transposed(&A_matrices[m], &B_transposed, &C_matrices[m]);
    }
    
    end = clock();
    cpu_time_used = ((double)(end - start)) / CLOCKS_PER_SEC;
    printf("time: %.4f s\n", cpu_time_used);
    
    // 计算K值
    double K2 = compute_K(C_matrices);
    printf("K: %.6f\n", K2);
    
    printf("\n=== 3.AVX2 ===\n");
    start = clock();
    
    // 重新转置B（确保公平比较）
    free_matrix(&B_transposed);
    B_transposed = transpose_matrix(&B);
    
    // 重新计算16个C矩阵
    for (int m = 0; m < NUM_A_MATRICES; m++) {
        matrix_multiply_avx2(&A_matrices[m], &B_transposed, &C_matrices[m]);
    }
    
    end = clock();
    cpu_time_used = ((double)(end - start)) / CLOCKS_PER_SEC;
    printf("time: %.4f s\n", cpu_time_used);
    
    // 计算K值
    double K3 = compute_K(C_matrices);
    printf("K: %.6f\n", K3);
    
    // 验证K值一致性
    printf("\n=== result ===\n");
    printf("K1: %.6f\n", K1);
    printf("K2: %.6f\n", K2);
    printf("K3: %.6f\n", K3);
    
    // 计算相对误差
    double avg_K = (K1 + K2 + K3) / 3.0;
    double error1 = fabs((K1 - avg_K) / avg_K) * 100;
    double error2 = fabs((K2 - avg_K) / avg_K) * 100;
    double error3 = fabs((K3 - avg_K) / avg_K) * 100;
    
    printf("\nxiangdui wucha:\n");
    printf("1: %.6f%%\n", error1);
    printf("2: %.6f%%\n", error2);
    printf("3: %.6f%%\n", error3);
    
    if (error1 < 0.001 && error2 < 0.001 && error3 < 0.001) {
        printf("the same k success\n");
    } else {
        printf("have error\n");
    }
    
    // 性能对比总结
    printf("\n=== compare===\n");
    printf("1 \n");
    printf("2\n");
    printf("3\n");
    
    // 清理内存
    for (int i = 0; i < NUM_A_MATRICES; i++) {
        free_matrix(&A_matrices[i]);
        free_matrix(&C_matrices[i]);
    }
    free_matrix(&B);
    free_matrix(&B_transposed);
    
    printf("\ncomplete！\n");
    
    return 0;
}
