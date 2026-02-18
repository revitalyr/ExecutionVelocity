# CMakeLists.txt for Execution Velocity Reporting System
# 
# This CMakeLists.txt uses dotnet CLI for building .NET projects
# This approach works with any CMake generator including Ninja
#
# Build with Ninja:
#   cmake -B build -G Ninja -DCMAKE_BUILD_TYPE=Debug
#   cmake --build build
#
# Or use the custom targets:
#   cmake --build . --target restore
#   cmake --build . --target build
#   cmake --build . --target test
#   cmake --build . --target clean

cmake_minimum_required(VERSION 3.20)
project(ExecutionVelocityReportingSystem)

# Find dotnet CLI
find_program(DOTNET_EXECUTABLE dotnet REQUIRED)

# Set default build type if not specified
if(NOT CMAKE_BUILD_TYPE)
    set(CMAKE_BUILD_TYPE "Debug" CACHE STRING "Build type" FORCE)
endif()

# Solution file path
set(SOLUTION_FILE "${CMAKE_SOURCE_DIR}/ExecutionVelocityReportingSystem.sln")

# Build configuration
set(BUILD_CONFIG "Debug")
set(BUILD_ARGS --configuration ${BUILD_CONFIG})

# Custom target: Restore NuGet packages
add_custom_target(restore
    COMMAND ${DOTNET_EXECUTABLE} restore ${SOLUTION_FILE}
    COMMENT "Restoring NuGet packages..."
    WORKING_DIRECTORY ${CMAKE_SOURCE_DIR}
)

# Custom target: Build the solution
add_custom_target(build
    COMMAND ${DOTNET_EXECUTABLE} build ${SOLUTION_FILE} ${BUILD_ARGS}
    COMMENT "Building the solution..."
    DEPENDS restore
    WORKING_DIRECTORY ${CMAKE_SOURCE_DIR}
)

# Custom target: Build individual projects
add_custom_target(build-core
    COMMAND ${DOTNET_EXECUTABLE} build ${CMAKE_SOURCE_DIR}/src/ExecutionVelocity.Core/ExecutionVelocity.Core.csproj ${BUILD_ARGS}
    COMMENT "Building ExecutionVelocity.Core..."
    DEPENDS restore
    WORKING_DIRECTORY ${CMAKE_SOURCE_DIR}
)

add_custom_target(build-application
    COMMAND ${DOTNET_EXECUTABLE} build ${CMAKE_SOURCE_DIR}/src/ExecutionVelocity.Application/ExecutionVelocity.Application.csproj ${BUILD_ARGS}
    COMMENT "Building ExecutionVelocity.Application..."
    DEPENDS restore
    WORKING_DIRECTORY ${CMAKE_SOURCE_DIR}
)

add_custom_target(build-infrastructure
    COMMAND ${DOTNET_EXECUTABLE} build ${CMAKE_SOURCE_DIR}/src/ExecutionVelocity.Infrastructure/ExecutionVelocity.Infrastructure.csproj ${BUILD_ARGS}
    COMMENT "Building ExecutionVelocity.Infrastructure..."
    DEPENDS restore
    WORKING_DIRECTORY ${CMAKE_SOURCE_DIR}
)

add_custom_target(build-api
    COMMAND ${DOTNET_EXECUTABLE} build ${CMAKE_SOURCE_DIR}/src/ExecutionVelocity.API/ExecutionVelocity.API.csproj ${BUILD_ARGS}
    COMMENT "Building ExecutionVelocity.API..."
    DEPENDS restore
    WORKING_DIRECTORY ${CMAKE_SOURCE_DIR}
)

# Custom target: Build all projects
add_custom_target(build-all
    COMMAND ${DOTNET_EXECUTABLE} build ${CMAKE_SOURCE_DIR}/src/ExecutionVelocity.Core/ExecutionVelocity.Core.csproj ${BUILD_ARGS}
    COMMAND ${DOTNET_EXECUTABLE} build ${CMAKE_SOURCE_DIR}/src/ExecutionVelocity.Application/ExecutionVelocity.Application.csproj ${BUILD_ARGS}
    COMMAND ${DOTNET_EXECUTABLE} build ${CMAKE_SOURCE_DIR}/src/ExecutionVelocity.Infrastructure/ExecutionVelocity.Infrastructure.csproj ${BUILD_ARGS}
    COMMAND ${DOTNET_EXECUTABLE} build ${CMAKE_SOURCE_DIR}/src/ExecutionVelocity.API/ExecutionVelocity.API.csproj ${BUILD_ARGS}
    COMMENT "Building all projects..."
    DEPENDS restore
    WORKING_DIRECTORY ${CMAKE_SOURCE_DIR}
)

# Custom target: Build and run tests
add_custom_target(test-all
    COMMAND ${DOTNET_EXECUTABLE} test ${CMAKE_SOURCE_DIR}/tests/ExecutionVelocity.Tests/ExecutionVelocity.Tests.csproj ${BUILD_ARGS}
    COMMENT "Running all tests..."
    DEPENDS build-all
    WORKING_DIRECTORY ${CMAKE_SOURCE_DIR}
)

# Custom target: Build in Release mode
add_custom_target(build-release
    COMMAND ${DOTNET_EXECUTABLE} build ${SOLUTION_FILE} --configuration Release
    COMMENT "Building in Release mode..."
    DEPENDS restore
    WORKING_DIRECTORY ${CMAKE_SOURCE_DIR}
)

# Custom target: Run tests
add_custom_target(test
    COMMAND ${DOTNET_EXECUTABLE} test ${CMAKE_SOURCE_DIR}/tests/ExecutionVelocity.Tests/ExecutionVelocity.Tests.csproj ${BUILD_ARGS}
    COMMENT "Running tests..."
    DEPENDS build
    WORKING_DIRECTORY ${CMAKE_SOURCE_DIR}
)

# Custom target: Clean build artifacts
add_custom_target(clean_solution
    COMMAND ${DOTNET_EXECUTABLE} clean ${SOLUTION_FILE}
    COMMENT "Cleaning build artifacts..."
    WORKING_DIRECTORY ${CMAKE_SOURCE_DIR}
)

# Custom target: Clean all (including bin/obj)
add_custom_target(clean_all
    COMMAND ${CMAKE_COMMAND} -E echo "Cleaning bin and obj folders..."
    COMMAND ${CMAKE_COMMAND} -E remove_directory ${CMAKE_SOURCE_DIR}/src/ExecutionVelocity.API/bin
    COMMAND ${CMAKE_COMMAND} -E remove_directory ${CMAKE_SOURCE_DIR}/src/ExecutionVelocity.API/obj
    COMMAND ${CMAKE_COMMAND} -E remove_directory ${CMAKE_SOURCE_DIR}/src/ExecutionVelocity.Application/bin
    COMMAND ${CMAKE_COMMAND} -E remove_directory ${CMAKE_SOURCE_DIR}/src/ExecutionVelocity.Application/obj
    COMMAND ${CMAKE_COMMAND} -E remove_directory ${CMAKE_SOURCE_DIR}/src/ExecutionVelocity.Core/bin
    COMMAND ${CMAKE_COMMAND} -E remove_directory ${CMAKE_SOURCE_DIR}/src/ExecutionVelocity.Core/obj
    COMMAND ${CMAKE_COMMAND} -E remove_directory ${CMAKE_SOURCE_DIR}/src/ExecutionVelocity.Infrastructure/bin
    COMMAND ${CMAKE_COMMAND} -E remove_directory ${CMAKE_SOURCE_DIR}/src/ExecutionVelocity.Infrastructure/obj
    COMMAND ${CMAKE_COMMAND} -E remove_directory ${CMAKE_SOURCE_DIR}/src/ExecutionVelocity.Demo/bin
    COMMAND ${CMAKE_COMMAND} -E remove_directory ${CMAKE_SOURCE_DIR}/src/ExecutionVelocity.Demo/obj
    COMMAND ${CMAKE_COMMAND} -E remove_directory ${CMAKE_SOURCE_DIR}/src/ExecutionVelocity.Demo.Console/bin
    COMMAND ${CMAKE_COMMAND} -E remove_directory ${CMAKE_SOURCE_DIR}/src/ExecutionVelocity.Demo.Console/obj
    COMMAND ${CMAKE_COMMAND} -E remove_directory ${CMAKE_SOURCE_DIR}/src/ExecutionVelocity.DemoGUI/bin
    COMMAND ${CMAKE_COMMAND} -E remove_directory ${CMAKE_SOURCE_DIR}/src/ExecutionVelocity.DemoGUI/obj
    COMMAND ${CMAKE_COMMAND} -E remove_directory ${CMAKE_SOURCE_DIR}/tests/ExecutionVelocity.Tests/bin
    COMMAND ${CMAKE_COMMAND} -E remove_directory ${CMAKE_SOURCE_DIR}/tests/ExecutionVelocity.Tests/obj
    COMMENT "Cleaning all bin and obj folders..."
)

# Print build instructions
message(STATUS "")
message(STATUS "===========================================")
message(STATUS "Execution Velocity Reporting System")
message(STATUS "===========================================")
message(STATUS "Configuration: ${CMAKE_BUILD_TYPE}")
message(STATUS "")
message(STATUS "CMake targets:")
message(STATUS "  cmake --build . --target restore          # Restore NuGet packages")
message(STATUS "  cmake --build . --target build            # Build Debug")
message(STATUS "  cmake --build . --target build-release    # Build Release")
message(STATUS "  cmake --build . --target test             # Run tests")
message(STATUS "  cmake --build . --target clean_solution    # Clean solution")
message(STATUS "  cmake --build . --target clean_all         # Clean all bin/obj")
message(STATUS "")
message(STATUS "Or use dotnet CLI directly:")
message(STATUS "  dotnet build ${SOLUTION_FILE}")
message(STATUS "  dotnet test ${CMAKE_SOURCE_DIR}/tests/ExecutionVelocity.Tests/ExecutionVelocity.Tests.csproj")
message(STATUS "")
