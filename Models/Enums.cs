namespace HelpdeskModule.Models
{
    public enum ProblemType
    {
        Hardware,
        Software,
        Network,
        Security,
        Other
    }

    public enum SubCategory
    {
        // Hardware
        Laptop, Printer, Monitor, Keyboard, Mouse, HardDrive, PowerSupply, Motherboard, GraphicsCard, Others_Hardware,
        // Software
        Punching,Windows, Email, Application, OperatingSystem, Database, Antivirus, Browser, Drivers, Others_Software,
        // Network
        WiFi, Router, Server, VPN, Firewall, InternetConnection, NetworkPrinter, NetworkStorage, Others_Network,
        // Security
        Malware, Phishing, DataBreach, PasswordReset, AccessControl, Encryption, Others_Security,
        // Other
        GeneralInquiry, Feedback, Training, Others_Other
    }
}