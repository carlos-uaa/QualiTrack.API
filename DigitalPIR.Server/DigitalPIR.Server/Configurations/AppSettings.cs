namespace DigitalPIR.Server.Configurations
{
    public class AppSettings
    {
        public string FilePath { get; set; }
        public string DigitalPIRUrl { get; set; }
        public string FFMpegPath { get; set; }
        public EnviromentSettings Enviroment { get; set; }
    }

    public class EnviromentSettings
    {
        public bool IsSuppliersTarget { get; set; }
        public bool production { get; set; }
    }
}
