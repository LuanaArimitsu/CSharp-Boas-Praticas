# Branch Analysis Guide for Claude Code

## Overview

This repository contains four long-lived branches representing different stages of code evolution, each with its own worktree for easy analysis. All branches are now available on the remote repository with comprehensive SCRIPTS-GUIDELINES.md documentation.

## Branch Structure

### 1. **main** - Complete Clean Architecture
- **Location**: `/Users/leonardo.romao/VsCodeProjects/alura-csharp-boas-praticas/projects/EcommerceCleanArch`
- **Purpose**: Final clean architecture with all best practices
- **Features**: Clean code + SOLID principles + Design patterns
- **Documentation**: `SCRIPTS-GUIDELINES.md` with complete examples

### 2. **branch-web-bad-code** - Intentionally Bad Code
- **Location**: `/Users/leonardo.romao/VsCodeProjects/alura-csharp-boas-praticas/projects/EcommerceCleanArch-branch-web-bad-code`
- **Purpose**: Demonstrates code smells and anti-patterns
- **Features**: God classes, tight coupling, poor formatting
- **Documentation**: `SCRIPTS-GUIDELINES.md` with bad practice examples

### 3. **branch-web-no-solid** - Clean Code Without Architecture
- **Location**: `/Users/leonardo.romao/VsCodeProjects/alura-csharp-boas-praticas/projects/EcommerceCleanArch-branch-web-no-solid`
- **Purpose**: Clean code without architectural principles
- **Features**: Good formatting but mixed responsibilities
- **Documentation**: `SCRIPTS-GUIDELINES.md` with clean code limitations

### 4. **branch-web-no-ds** - SOLID Without Design Patterns
- **Location**: `/Users/leonardo.romao/VsCodeProjects/alura-csharp-boas-praticas/projects/EcommerceCleanArch-branch-web-no-ds`
- **Purpose**: SOLID principles with simple implementations
- **Features**: Proper separation but basic patterns
- **Documentation**: `SCRIPTS-GUIDELINES.md` with SOLID examples

## Remote Repository Access

All branches are available on the remote repository:
- **Repository**: `https://github.com/lleonardogr/EcommerceBoasPraticas.git`
- **Branches**: `main`, `branch-web-bad-code`, `branch-web-no-solid`, `branch-web-no-ds`, `branch-web-main`
- **SonarCloud Pattern**: All branches follow the `branch-*` pattern for long-lived branch analysis

## For Claude Code Analysis

### Method 1: Switch Between Branches
```bash
# From main repository
cd /Users/leonardo.romao/VsCodeProjects/alura-csharp-boas-praticas/projects/EcommerceCleanArch

# Switch to any branch for analysis
git checkout branch-web-bad-code    # Bad code examples
git checkout branch-web-no-solid    # Clean code without SOLID
git checkout branch-web-no-ds       # SOLID without design patterns
git checkout main                   # Complete clean architecture
```

### Method 2: Use Worktrees (Current Setup)
```bash
# Each version has its own directory
cd /Users/leonardo.romao/VsCodeProjects/alura-csharp-boas-praticas/projects/EcommerceCleanArch-branch-web-bad-code
cd /Users/leonardo.romao/VsCodeProjects/alura-csharp-boas-praticas/projects/EcommerceCleanArch-branch-web-no-solid
cd /Users/leonardo.romao/VsCodeProjects/alura-csharp-boas-praticas/projects/EcommerceCleanArch-branch-web-no-ds
cd /Users/leonardo.romao/VsCodeProjects/alura-csharp-boas-praticas/projects/EcommerceCleanArch
```

### Method 3: Clone Specific Branches
```bash
# Clone and checkout specific branch
git clone https://github.com/lleonardogr/EcommerceBoasPraticas.git
cd EcommerceBoasPraticas
git checkout branch-web-bad-code
```

## Key Files for Analysis

### In Each Branch:
- **SCRIPTS-GUIDELINES.md** - Comprehensive documentation with examples
- **src/EcommerceCleanArch.App/Application/Services/** - Service layer evolution
- **src/EcommerceCleanArch.App/Domain/Entities/** - Entity design progression
- **src/EcommerceCleanArch.App/Domain/Factories/** - Factory pattern examples (where applicable)

### Specific Analysis Points:

#### Bad Code Branch (`branch-web-bad-code`)
- `Application/Services/EcommerceMegaService.cs` - 567-line God class
- `Application/Services/TightlyCoupledService.cs` - Dependency violations
- `Domain/Entities/Product.cs` - Poor entity design

#### Clean Code Branch (`branch-web-no-solid`)
- `Application/Services/SimpleProductService.cs` - Clean but violates SRP
- `Application/Services/SimpleNotificationService.cs` - Good formatting, poor architecture

#### SOLID Branch (`branch-web-no-ds`)
- `Application/Services/ProductService.cs` - Proper SRP implementation
- `Application/Services/OrderService.cs` - Clean dependency injection
- `Application/Services/SimpleNotificationService.cs` - Basic OCP compliance

#### Complete Branch (`main`)
- `Application/Services/ProductService.cs` - Full SOLID compliance
- `Domain/Factories/ProductFactory.cs` - Factory pattern implementation
- `Application/Services/OrderNotificationObserver.cs` - Observer pattern

## Analysis Recommendations

### For Teaching Material Creation:
1. **Start with `branch-web-bad-code`** to identify problems
2. **Progress to `branch-web-no-solid`** to show basic improvements
3. **Move to `branch-web-no-ds`** to demonstrate SOLID benefits
4. **End with `main`** to show complete architecture

### For Code Reviews:
1. **Compare similar files** across branches
2. **Focus on service layer** evolution
3. **Examine entity design** progression
4. **Study pattern implementations** in final version

### For Metrics Analysis:
- **Line count reduction** in service classes
- **Complexity metrics** across versions
- **Testability improvements** with each evolution
- **Coupling measurements** between components

## Documentation Cross-References

Each branch's SCRIPTS-GUIDELINES.md contains:
- **Specific code examples** for that evolution stage
- **Before/after comparisons** where applicable
- **Teaching points** for video script creation
- **Cross-references** to other versions

## Branch Maintenance

All branches are:
- ✅ **Long-lived** - Will not be deleted or rebased
- ✅ **Documented** - Each has comprehensive SCRIPTS-GUIDELINES.md
- ✅ **Pushed to remote** - Available for cloning and analysis
- ✅ **Cross-referenced** - Easy navigation between versions

## For Claude Code Sessions

When analyzing with Claude Code:
1. **Specify the branch/directory** you want to analyze
2. **Reference the SCRIPTS-GUIDELINES.md** for context
3. **Compare across branches** for evolution understanding
4. **Focus on specific patterns** or principles as needed

This setup provides maximum flexibility for educational content creation and code analysis across all evolution stages.