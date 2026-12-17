using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

namespace CursorCompanionFinish.Services
{
    public class WallpaperService
    {
        // Путь к обоям, которые были установлены до первого изменения приложением.
        private string _userWallpaperPath;

        // Флаг не позволяет восстанавливать фон, если приложение его не меняло.
        private bool _wallpaperChangedByApp;

        private static class NativeMethods
        {
            public const uint SPI_SETDESKWALLPAPER = 0x0014;
            public const uint SPIF_UPDATEINIFILE = 0x01;
            public const uint SPIF_SENDCHANGE = 0x02;

            [DllImport("user32.dll", CharSet = CharSet.Auto)]
            public static extern bool SystemParametersInfo(
                uint uiAction,
                uint uiParam,
                string pvParam,
                uint fWinIni);
        }

        public WallpaperService()
        {
            Debug.WriteLine("WallpaperService инициализирован");
            _userWallpaperPath = null;
            _wallpaperChangedByApp = false;
        }

        /// <summary>
        /// Сохраняет исходный путь к обоям только один раз — перед первым изменением.
        /// </summary>
        public void SaveCurrentUserWallpaper()
        {
            if (!string.IsNullOrEmpty(_userWallpaperPath))
            {
                Debug.WriteLine("Исходный путь к обоям уже сохранён: " + _userWallpaperPath);
                return;
            }

            try
            {
                _userWallpaperPath = GetCurrentWallpaperPathFromRegistry();
                Debug.WriteLine("Сохранён путь к пользовательским обоям: " + _userWallpaperPath);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Ошибка сохранения пути к обоям: " + ex.Message);
            }
        }

        /// <summary>
        /// Меняет обои рабочего стола на указанное изображение.
        /// </summary>
        public bool ChangeWallpaper(string imagePath)
        {
            try
            {
                Debug.WriteLine("=== СМЕНА ОБОЕВ ===");
                Debug.WriteLine("Путь к изображению: " + imagePath);

                if (string.IsNullOrEmpty(imagePath))
                {
                    Debug.WriteLine("Ошибка: путь к изображению пуст");
                    return false;
                }

                if (!File.Exists(imagePath))
                {
                    Debug.WriteLine("Ошибка: файл не существует по пути " + imagePath);
                    return false;
                }

                FileInfo fileInfo = new FileInfo(imagePath);
                Debug.WriteLine("Размер файла: " + fileInfo.Length + " байт");

                bool result = NativeMethods.SystemParametersInfo(
                    NativeMethods.SPI_SETDESKWALLPAPER,
                    0,
                    imagePath,
                    NativeMethods.SPIF_UPDATEINIFILE | NativeMethods.SPIF_SENDCHANGE);

                Debug.WriteLine("Результат смены обоев: " + result);

                if (result)
                {
                    _wallpaperChangedByApp = true;
                    Debug.WriteLine("Обои успешно изменены на: " + Path.GetFileName(imagePath));
                }
                else
                {
                    Debug.WriteLine("Не удалось изменить обои через WinAPI");
                }

                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Ошибка при смене обоев: " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Восстанавливает исходные обои, только если приложение ранее меняло фон.
        /// </summary>
        public void RestoreOriginalWallpaper()
        {
            if (!_wallpaperChangedByApp)
            {
                Debug.WriteLine("Восстановление пропущено: приложение не меняло обои");
                return;
            }

            try
            {
                Debug.WriteLine("=== ВОССТАНОВЛЕНИЕ ОБОЕВ ПОЛЬЗОВАТЕЛЯ ===");

                if (string.IsNullOrEmpty(_userWallpaperPath))
                {
                    Debug.WriteLine("Исходный путь к обоям не был сохранён; восстановление отменено");
                    return;
                }

                if (!File.Exists(_userWallpaperPath))
                {
                    Debug.WriteLine("Исходный файл обоев не существует: " + _userWallpaperPath);
                    return;
                }

                bool result = NativeMethods.SystemParametersInfo(
                    NativeMethods.SPI_SETDESKWALLPAPER,
                    0,
                    _userWallpaperPath,
                    NativeMethods.SPIF_UPDATEINIFILE | NativeMethods.SPIF_SENDCHANGE);

                Debug.WriteLine("Результат восстановления обоев: " + result);

                if (result)
                {
                    _wallpaperChangedByApp = false;
                    Debug.WriteLine("Обои пользователя успешно восстановлены");
                }
                else
                {
                    Debug.WriteLine("Не удалось восстановить обои пользователя");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Ошибка при восстановлении обоев: " + ex.Message);
            }
        }

        /// <summary>
        /// Читает путь к текущим обоям из реестра Windows.
        /// </summary>
        private string GetCurrentWallpaperPathFromRegistry()
        {
            try
            {
                using (Microsoft.Win32.RegistryKey key =
                    Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop"))
                {
                    if (key != null)
                    {
                        string wallpaperPath = key.GetValue("Wallpaper") as string;

                        if (!string.IsNullOrEmpty(wallpaperPath))
                        {
                            Debug.WriteLine("Прочитан путь из реестра: " + wallpaperPath);
                            return wallpaperPath;
                        }

                        Debug.WriteLine("Значение Wallpaper в реестре пустое");
                    }
                    else
                    {
                        Debug.WriteLine("Не удалось открыть ключ реестра Control Panel\\Desktop");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Ошибка чтения реестра: " + ex.Message);
            }

            return GetWallpaperFromIniFile();
        }

        /// <summary>
        /// Альтернативный метод получения пути к обоям из system.ini.
        /// </summary>
        private string GetWallpaperFromIniFile()
        {
            try
            {
                string systemIniPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Windows),
                    "system.ini");

                if (File.Exists(systemIniPath))
                {
                    string[] lines = File.ReadAllLines(systemIniPath);
                    foreach (string line in lines)
                    {
                        if (line.StartsWith("Wallpaper=", StringComparison.OrdinalIgnoreCase))
                        {
                            string wallpaperPath = line.Substring("Wallpaper=".Length).Trim();
                            Debug.WriteLine("Прочитан путь из system.ini: " + wallpaperPath);
                            return wallpaperPath;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Ошибка чтения system.ini: " + ex.Message);
            }

            return null;
        }

        /// <summary>
        /// Проверяет, существует ли изображение по указанному пути.
        /// </summary>
        public bool IsWallpaperExists(string imagePath)
        {
            return !string.IsNullOrEmpty(imagePath) && File.Exists(imagePath);
        }

        /// <summary>
        /// Возвращает сохранённый путь к исходным пользовательским обоям.
        /// </summary>
        public string GetSavedUserWallpaperPath()
        {
            return _userWallpaperPath;
        }
    }
}
