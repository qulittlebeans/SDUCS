#include <iostream>
#include <fstream>
#include <sstream>
#include <string>
#include <vector>
#include <map>
#include <iomanip>
#include <cstdlib>
#include <cstring>
#include <cerrno>
#include <sys/stat.h>

// 存储单个内存映射区域的信息
struct MemoryMapping {
    // 基础信息（来自/proc/[PID]/maps）
    unsigned long long start_addr; // 起始地址（十六进制）
    unsigned long long end_addr;   // 结束地址（十六进制）
    std::string perms;             // 权限（r=读、w=写、x=执行、s=共享）
    unsigned long long offset;     // 偏移量（文件在内存中的偏移）
    std::string dev;               // 设备号（如08:01）
    unsigned long inode;           // inode号（文件索引节点）
    std::string pathname;          // 映射文件路径（或匿名映射等）

    // 扩展信息（来自/proc/[PID]/smaps，可选读取）
    unsigned long size_kb;         // 区域总大小（KB）
    unsigned long rss_kb;          // 实际物理内存占用（KB，RSS）
    unsigned long pss_kb;          // 比例共享内存（KB，PSS）
    unsigned long shared_clean_kb; // 共享干净内存（KB）
    unsigned long shared_dirty_kb; // 共享脏内存（KB）
    unsigned long private_clean_kb;// 私有干净内存（KB）
    unsigned long private_dirty_kb;// 私有脏内存（KB）
    unsigned long referenced_kb;   // 被引用内存（KB）
    unsigned long anonymous_kb;    // 匿名内存（KB，无对应文件）
    unsigned long swap_kb;         // 交换空间占用（KB）
    unsigned long kernel_pagesize_kb; // 内核页面大小（KB）
    unsigned long mmu_pagesize_kb; // MMU页面大小（KB）
    unsigned long locked_kb;       // 锁定内存（KB，不被换出）
};
class PMap {
private:
    std::vector<MemoryMapping> mappings;
    
    bool fileExists(const std::string& path) {
        struct stat buffer;
        return (stat(path.c_str(), &buffer) == 0);
    }
    
    void parseMaps(pid_t pid) {
        std::string maps_path = "/proc/" + std::to_string(pid) + "/maps";
        
        if (!fileExists(maps_path)) {
            std::cerr << "Error: Process " << pid << " does not exist or no permission to access" << std::endl;
            return;
        }
        
        std::ifstream maps_file(maps_path);
        if (!maps_file.is_open()) {
            std::cerr << "Error: Cannot open " << maps_path << " - " << strerror(errno) << std::endl;
            return;
        }
        
        std::string line;
        mappings.clear();
        
        while (std::getline(maps_file, line)) {
            if (line.empty()) continue;
            
            MemoryMapping mapping = {};
            std::istringstream iss(line);
            std::string addr_range, offset_str, inode_str;
            
            // Parse the fixed format parts
            if (!(iss >> addr_range >> mapping.perms >> offset_str >> mapping.dev >> inode_str)) {
                continue;
            }
            
            // Parse address range
            size_t dash_pos = addr_range.find('-');
            if (dash_pos != std::string::npos) {
                try {
                    mapping.start_addr = std::stoull(addr_range.substr(0, dash_pos), nullptr, 16);
                    mapping.end_addr = std::stoull(addr_range.substr(dash_pos + 1), nullptr, 16);
                } catch (const std::exception& e) {
                    continue;
                }
            } else {
                continue;
            }
            
            // Parse offset
            try {
                mapping.offset = std::stoull(offset_str, nullptr, 16);
            } catch (const std::exception& e) {
                mapping.offset = 0;
            }
            
            // Parse inode
            try {
                mapping.inode = std::stoul(inode_str);
            } catch (const std::exception& e) {
                mapping.inode = 0;
            }
            
            // Get pathname (remaining part of line)
            std::getline(iss, mapping.pathname);
            if (!mapping.pathname.empty() && mapping.pathname[0] == ' ') {
                mapping.pathname = mapping.pathname.substr(1);
            }
            
            // Initialize extended fields
            mapping.size_kb = (mapping.end_addr - mapping.start_addr) / 1024;
            mapping.rss_kb = 0;
            mapping.pss_kb = 0;
            mapping.shared_clean_kb = 0;
            mapping.shared_dirty_kb = 0;
            mapping.private_clean_kb = 0;
            mapping.private_dirty_kb = 0;
            mapping.referenced_kb = 0;
            mapping.anonymous_kb = 0;
            mapping.swap_kb = 0;
            mapping.kernel_pagesize_kb = 0;
            mapping.mmu_pagesize_kb = 0;
            mapping.locked_kb = 0;
            
            mappings.push_back(mapping);
        }
    }
    
    void parseSMaps(pid_t pid) {
        std::string smaps_path = "/proc/" + std::to_string(pid) + "/smaps";
        
        if (!fileExists(smaps_path)) {
            return;
        }
        
        std::ifstream smaps_file(smaps_path);
        if (!smaps_file.is_open()) {
            return;
        }
        
        std::string line;
        int current_mapping = -1;
        MemoryMapping* current_map = nullptr;
        
        while (std::getline(smaps_file, line)) {
            if (line.empty()) continue;
            
            // Check if this is a new mapping header
            if (line.find('-') != std::string::npos) {
                current_mapping++;
                if (current_mapping < mappings.size()) {
                    current_map = &mappings[current_mapping];
                } else {
                    current_map = nullptr;
                }
                continue;
            }
            
            if (!current_map) continue;
            
            // Parse smaps entries
            std::istringstream iss(line);
            std::string key;
            iss >> key;
            
            unsigned long value = 0;
            std::string unit;
            if (iss >> value) {
                if (key == "Size:") current_map->size_kb = value;
                else if (key == "Rss:") current_map->rss_kb = value;
                else if (key == "Pss:") current_map->pss_kb = value;
                else if (key == "Shared_Clean:") current_map->shared_clean_kb = value;
                else if (key == "Shared_Dirty:") current_map->shared_dirty_kb = value;
                else if (key == "Private_Clean:") current_map->private_clean_kb = value;
                else if (key == "Private_Dirty:") current_map->private_dirty_kb = value;
                else if (key == "Referenced:") current_map->referenced_kb = value;
                else if (key == "Anonymous:") current_map->anonymous_kb = value;
                else if (key == "Swap:") current_map->swap_kb = value;
                else if (key == "KernelPageSize:") current_map->kernel_pagesize_kb = value;
                else if (key == "MMUPageSize:") current_map->mmu_pagesize_kb = value;
                else if (key == "Locked:") current_map->locked_kb = value;
            }
        }
    }
    
public:
    bool displayMaps(pid_t pid, bool extended = false, bool full_extended = false) {
        parseMaps(pid);
        
        if (mappings.empty()) {
            std::cerr << "No memory mappings to display for process " << pid << std::endl;
            return false;
        }
        
        if (extended || full_extended) {
            parseSMaps(pid);
        }
        
        // Reset fill character and other format flags
        std::cout << std::dec << std::setfill(' ');
        
        if (full_extended) {
            // Full extended format (like pmap -X) - Show maximum details
            std::cout << std::left << std::setw(18) << "Address" 
                      << std::right 
                      << std::setw(8) << "Size"
                      << std::setw(8) << "RSS"
                      << std::setw(8) << "PSS"
                      << std::setw(8) << "Referenced"
                      << std::setw(8) << "Anonymous"
                      << std::setw(8) << "Swap"
                      << std::setw(8) << "Locked"
                      << std::setw(6) << "Mode"
                      << "  Mapping" << std::endl;
            std::cout << std::string(90, '-') << std::endl;
            
            unsigned long total_size = 0, total_rss = 0, total_pss = 0;
            unsigned long total_referenced = 0, total_anonymous = 0, total_swap = 0, total_locked = 0;
            
            for (const auto& mapping : mappings) {
                std::cout << std::hex << std::setw(16) << mapping.start_addr << "-" 
                          << std::setw(16) << mapping.end_addr 
                          << std::dec
                          << std::setw(8) << mapping.size_kb
                          << std::setw(8) << mapping.rss_kb
                          << std::setw(8) << mapping.pss_kb
                          << std::setw(8) << mapping.referenced_kb
                          << std::setw(8) << mapping.anonymous_kb
                          << std::setw(8) << mapping.swap_kb
                          << std::setw(8) << mapping.locked_kb
                          << std::setw(6) << mapping.perms
                          << "  " << mapping.pathname << std::endl;
                
                total_size += mapping.size_kb;
                total_rss += mapping.rss_kb;
                total_pss += mapping.pss_kb;
                total_referenced += mapping.referenced_kb;
                total_anonymous += mapping.anonymous_kb;
                total_swap += mapping.swap_kb;
                total_locked += mapping.locked_kb;
            }
            
            std::cout << std::string(90, '-') << std::endl;
            std::cout << std::left << std::setw(18) << "Total:"
                      << std::right
                      << std::setw(8) << total_size << "K"
                      << std::setw(8) << total_rss << "K"
                      << std::setw(8) << total_pss << "K"
                      << std::setw(8) << total_referenced << "K"
                      << std::setw(8) << total_anonymous << "K"
                      << std::setw(8) << total_swap << "K"
                      << std::setw(8) << total_locked << "K" << std::endl;
            
        } else if (extended) {
            // Extended format (like pmap -x) - Show basic memory statistics
            std::cout << std::left << std::setw(18) << "Address" 
                      << std::right 
                      << std::setw(8) << "Size"
                      << std::setw(8) << "RSS"
                      << std::setw(8) << "Shared"
                      << std::setw(8) << "Private"
                      << std::setw(8) << "Dirty"
                      << std::setw(6) << "Mode"
                      << "  Mapping" << std::endl;
            std::cout << std::string(75, '-') << std::endl;
            
            unsigned long total_size = 0, total_rss = 0, total_shared = 0;
            unsigned long total_private = 0, total_dirty = 0;
            
            for (const auto& mapping : mappings) {
                unsigned long shared = mapping.shared_clean_kb + mapping.shared_dirty_kb;
                unsigned long private_kb = mapping.private_clean_kb + mapping.private_dirty_kb;
                unsigned long dirty = mapping.shared_dirty_kb + mapping.private_dirty_kb;
                
                std::cout << std::hex << std::setw(16) << mapping.start_addr << "-" 
                          << std::setw(16) << mapping.end_addr 
                          << std::dec
                          << std::setw(8) << mapping.size_kb
                          << std::setw(8) << mapping.rss_kb
                          << std::setw(8) << shared
                          << std::setw(8) << private_kb
                          << std::setw(8) << dirty
                          << std::setw(6) << mapping.perms
                          << "  " << mapping.pathname << std::endl;
                
                total_size += mapping.size_kb;
                total_rss += mapping.rss_kb;
                total_shared += shared;
                total_private += private_kb;
                total_dirty += dirty;
            }
            
            std::cout << std::string(75, '-') << std::endl;
            std::cout << std::left << std::setw(18) << "Total:"
                      << std::right
                      << std::setw(8) << total_size << "K"
                      << std::setw(8) << total_rss << "K"
                      << std::setw(8) << total_shared << "K"
                      << std::setw(8) << total_private << "K"
                      << std::setw(8) << total_dirty << "K" << std::endl;
            
        } else {
            // Simple format (default pmap) - Just show the basic mapping
            std::cout << "Address           Perms Offset    Dev   Inode   Mapping" << std::endl;
            std::cout << std::string(70, '-') << std::endl;
            
            for (const auto& mapping : mappings) {
                std::cout << std::hex << std::setw(16) << mapping.start_addr << "-"
                          << std::setw(16) << mapping.end_addr << " "
                          << std::setw(4) << std::left << mapping.perms << " "
                          << std::setw(8) << std::right << std::setfill('0') << mapping.offset << " "
                          << std::setfill(' ') << std::setw(5) << std::left << mapping.dev << " "
                          << std::dec << std::setw(7) << mapping.inode;
                if (!mapping.pathname.empty()) {
                    std::cout << "   " << mapping.pathname;
                }
                std::cout << std::endl;
            }
        }
        结构体MemoryMapping：相当于 “内存映射信息的容器”，将分散在maps和smaps中的信息整合到一个结构体，方便管理和输出。
        return true;
    }
};

void printUsage(const char* progname) {
    std::cout << "Usage: " << progname << " [options] <pid>" << std::endl;
    std::cout << "Options:" << std::endl;
    std::cout << "  -x    Extended format (show basic memory statistics)" << std::endl;
    std::cout << "  -X    Show detailed extended format (show advanced memory statistics)" << std::endl;
    std::cout << "  -h    Show this help message" << std::endl;
    std::cout << std::endl;
    std::cout << "Differences between -x and -X:" << std::endl;
    std::cout << "  -x: Shows Size, RSS, Shared, Private, Dirty memory" << std::endl;
    std::cout << "  -X: Shows Size, RSS, PSS, Referenced, Anonymous, Swap, Locked memory" << std::endl;
}

int main(int argc, char* argv[]) {
    if (argc < 2) {
        printUsage(argv[0]);
        return 1;
    }
    
    bool extended = false;
    bool full_extended = false;
    pid_t pid = -1;
    
    for (int i = 1; i < argc; i++) {
        if (strcmp(argv[i], "-x") == 0) {
            extended = true;
        } else if (strcmp(argv[i], "-X") == 0) {
            full_extended = true;
        } else if (strcmp(argv[i], "-h") == 0 || strcmp(argv[i], "--help") == 0) {
            printUsage(argv[0]);
            return 0;
        } else {
            // Assume it's the PID
            try {
                pid = std::atoi(argv[i]);
            } catch (const std::exception& e) {
                std::cerr << "Error: Invalid PID '" << argv[i] << "'" << std::endl;
                return 1;
            }
        }
    }
    
    if (pid <= 0) {
        std::cerr << "Error: Please specify a valid PID" << std::endl;
        std::cerr << "Use '" << argv[0] << " -h' for help" << std::endl;
        return 1;
    }
    
    PMap pmap;
    
    if (!pmap.displayMaps(pid, extended, full_extended)) {
        return 1;
    }
    
    return 0;
}
