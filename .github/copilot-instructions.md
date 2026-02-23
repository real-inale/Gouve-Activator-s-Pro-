<!-- Use this file to provide workspace-specific custom instructions to Copilot. For more details, visit https://code.visualstudio.com/docs/copilot/copilot-customization#_use-a-githubcopilotinstructionsmd-file -->

## Gouve-Activator-s-Pro Development Guidelines

### Project Overview
GouveActivatorPro is a professional C# WPF application for Windows system administration, featuring:
- Windows and Office activation (controlled lab environment)
- Post-format software installation via winget
- System cleaning utilities
- Antivirus status checking

### Architecture Principles
- **Modular Design:** Separate modules for each functionality
- **Service-Based:** PowerShell integration through service layer
- **MVVM-Ready:** UI separated from business logic
- **Async Operations:** All long-running tasks use async/await

### Code Style
- Follow Microsoft C# coding conventions
- Use async/await for all I/O operations
- Implement proper error handling with try-catch
- Add XML documentation comments to public methods

### Key Components
- **Core:** AppController (orchestrates modules), SystemDetector (OS detection)
- **Modules:** ActivatorsModule, SoftwareInstaller, SystemCleaner, AntivirusChecker
- **Services:** PowerShellService (command execution), ProgressService (UI updates)
- **UI:** MainWindow with navigation to Pages

### Development Workflow
1. Test all PowerShell commands before integration
2. Use ProgressService for UI updates
3. Implement proper async exception handling
4. Validate administrator privileges at startup
5. Run in controlled lab environment only

### UI/UX Standards
- Dark mode theme with neon blue accents (#3B82F6)
- Consistent button styling (PrimaryButtonStyle)
- Progress bar feedback for long operations
- Status messages in real-time
- Emoji icons for visual clarity

### Building and Deployment
- Target Framework: .NET 8 Windows
- Output: WinExe (Windows Application)
- Publish as single executable with: `dotnet publish -c Release`
- Requires administrator privileges to run
