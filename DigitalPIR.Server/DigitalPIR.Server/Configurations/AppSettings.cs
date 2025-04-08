namespace DigitalPIR.Server.Configurations
{
    public class AppSettings
    {
        public string FilePath { get; set; }
        public string DigitalPIRUrl { get; set; }
        public EnvironmentSettings Enviroment { get; set; }
    }

    public class EnvironmentSettings
    {
        public bool IsSupplierTarget { get; set; }
    }
}
