//namespace DigitalPIR.Server.Services.BackgroundServices
//{
//    public class DailyCleanupService : BackgroundService
//    {
//        private readonly IHttpClientFactory _httpClientFactory;
//        private readonly ILogger<DailyCleanupService> _logger;

//        public DailyCleanupService(IHttpClientFactory httpClientFactory, ILogger<DailyCleanupService> logger)
//        {
//            _httpClientFactory = httpClientFactory;
//            _logger = logger;
//        }

//        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//        {
//            while (!stoppingToken.IsCancellationRequested)
//            {
//                var now = DateTime.Now;
//                var targetTime = new DateTime(now.Year, now.Month, now.Day, 18, 00, 0); // 6:00 PM

//                if (now > targetTime)
//                    targetTime = targetTime.AddDays(1); // Si ya pasó, espera hasta mañana

//                var delay = targetTime - now;
//                _logger.LogInformation($"Next cleanup scheduled in {delay.TotalMinutes} minutes.");

//                await Task.Delay(delay, stoppingToken);

//                try
//                {
//                    var response = new ServiceResponse<bool>();
//                    try
//                    {
//                        var tempPath = "D:\\DigitalPIR_Files_Temp";
//                        try
//                        {
//                            // 🔥 Borra todos los archivos en todas las subcarpetas
//                            var allFiles = Directory.GetFiles(tempPath, "*", SearchOption.AllDirectories);
//                            foreach (var file in allFiles)
//                            {
//                                File.Delete(file);
//                            }

//                            // 🧹 Borra todas las carpetas (de abajo hacia arriba)
//                            var allDirs = Directory.GetDirectories(tempPath, "*", SearchOption.AllDirectories)
//                                                   .OrderByDescending(d => d.Length); // Primero las más profundas
//                            foreach (var dir in allDirs)
//                            {
//                                if (Directory.Exists(dir) && Directory.GetFileSystemEntries(dir).Length == 0)
//                                {
//                                    Directory.Delete(dir);
//                                }
//                            }

//                            // 🧼 Finalmente, borra la carpeta raíz si quedó vacía
//                            //if (Directory.GetFileSystemEntries(tempPath).Length == 0)
//                            //{
//                            //    Directory.Delete(tempPath);
//                            //}
//                        }
//                        catch (Exception ex)
//                        {
//                            _logger.LogError(ex, $"Error al limpiar la carpeta temporal: {tempPath}");
//                        }

//                        response.Data = true;
//                        response.Success = true;
//                        response.Message = "Temporary files deleted successfully.";
//                    }
//                    catch (Exception ex)
//                    {
//                        response.Success = false;
//                        response.Message = ex.Message + ex.InnerException;
//                    }

//                    if (response.Success)
//                        _logger.LogInformation("Ruta eliminada exitosamente a las 6:00 PM.");
//                    else
//                        _logger.LogWarning($"Error al eliminar ruta: {response.Message}");
//                }
//                catch (Exception ex)
//                {
//                    _logger.LogError(ex, "Error durante la eliminación programada.");
//                }
//            }
//        }
//    }
//}
