
using System;
using System.Windows.Forms;
using Vintasoft.Twain;

namespace RegScan
{
    public class ScannerConnectionObj
    {

        private static DeviceManager _deviceManager;
        private static Device _currentScanner;

        // Default values for scanner settings.
        private const bool _defaultUseDocumentFeeder = false;
        private const bool _defaultUseDuplex = false;
        private bool _showTwainUI = true;
        private bool _showProgress = true;

        // Indicators if certain settings can be used by the current scanner
        private bool _canUseDocumentFeeder;
        private bool _canUseDuplex;

        // Publicly available properties
        public static DeviceManager DeviceManager { get { return _deviceManager; } }
        public static Device CurrentScanner { get { return _currentScanner; } }

        public bool UseDocumentFeeder { get { return _canUseDocumentFeeder && _defaultUseDocumentFeeder; } }
        public bool UseDuplex { get { return _canUseDuplex && _defaultUseDuplex; } }
        public bool ShowTwainUI { get { return _showTwainUI; } set { _showTwainUI = value; } }
        public bool ShowProgressIndicatorUI
        {
            get { return _showProgress; }
            set { _showProgress = value; }
        }

        public bool CanUseDocumentFeeder { get { return _canUseDocumentFeeder; } }
        public bool CanUseDuplex { get { return _canUseDuplex; } }

        public ScannerConnectionObj(Form currentForm)
        {
            // On init get the default devices capabilities
            CheckDeviceCapabilities(currentForm);
        }

        public static DeviceManager GetDeviceManager(Form currentForm)
        {
            OpenDeviceManager(currentForm);

            // return the device manager
            return _deviceManager;
        }

        /// <summary>
        /// If not already created, create and open a connection to a device manager.
        /// </summary>

        public static void OpenDeviceManager(Form currentForm)
        {
            try
            {
                if (_deviceManager == null)
                {
                    _deviceManager = new DeviceManager(
                        currentForm,
                        CountryCode.Canada,
                        LanguageType.EnglishCanadian);
                }   
                if (_deviceManager.State != DeviceManagerState.Opened)
                {
                    _deviceManager.Open();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        /// <summary>
        /// Used when a task with device manager is complete. Ensures connections are disposed of
        /// and memory can be reallocated.
        /// </summary>

        public void CloseDeviceManager()
        {
            DeviceManager manager = _deviceManager;

            if (manager == null)
                return;

            try
            {
                if (manager.State == DeviceManagerState.Opened)
                {
                    manager.Close();
                }
            }
            catch (Exception ex)
            {
                UtilityObj.WriteLog(UtilityObj.error,
                    "TWAIN: DeviceManager.Close() failed: " + ex);
            }
            finally
            {
                try
                {
                    manager.Dispose();
                }
                catch (Exception ex)
                {
                    UtilityObj.WriteLog(UtilityObj.error,
                        "TWAIN: DeviceManager.Dispose() failed: " + ex);
                }
                finally
                {
                    if (Object.ReferenceEquals(_deviceManager, manager))
                        _deviceManager = null;
                }
            }
        }


        /// <summary>
        /// Get the default device for the current _deviceManager and open a connection.
        /// </summary>
        public void OpenScanner()
        {
            try
            {
                if (_deviceManager == null)
                    throw new InvalidOperationException(
                        "DeviceManager is null.");

                if (_deviceManager.Devices.Count == 0)
                    throw new InvalidOperationException(
                        "No scanning devices are available.");

                _currentScanner = _deviceManager.DefaultDevice
                    ?? throw new InvalidOperationException(
                        "No default scanner configured.");
         
                _currentScanner.Open();
            }
            catch (Exception e)
            {
                throw;
            }
        }


        /// <summary>
        /// Given a list of device capabilities return true if the Auto Feeder is included
        /// </summary>
        /// <param name="capabilities">List of device capabilities</param>
        /// <returns>True if the device can use an auto feeder, false otherwise</returns>
        public bool CheckADF(DeviceCapabilityCollection capabilities)
        {
            // Determine if the scanner can use the automatic document feeder
            Vintasoft.Twain.DeviceCapability autoFeederCap = capabilities.Find(
                Vintasoft.Twain.DeviceCapabilityId.AutoFeed);
            return autoFeederCap != null;
        }

        /// <summary>
        /// Given a list of device capabilities return true if Duplex (double sided) scanning is 
        /// included
        /// </summary>
        /// <param name="capabilities">List of device capabilities</param>
        /// <returns>True if the device can use an duplex features, false otherwise</returns>
        public bool CheckDuplex(DeviceCapabilityCollection capabilities)
        {
            // Determine if the scanner can scan double sided documents.
            Vintasoft.Twain.DeviceCapability duplexEnabledCap = capabilities.Find(
                Vintasoft.Twain.DeviceCapabilityId.DuplexEnabled);
            return duplexEnabledCap != null;
        }

        /// <summary>
        /// Get and Set CanUse properties based on the default devices list of capabilities.
        /// </summary>

        public void CheckDeviceCapabilities(Form form)
        {
            try
            {
                OpenDeviceManager(form);

                OpenScanner();

                if (_currentScanner == null)
                    throw new InvalidOperationException(
                        "Current scanner is null after OpenScanner.");

                DeviceCapabilityCollection deviceCapabilities =
                    _currentScanner.Capabilities;

                _canUseDocumentFeeder =
                    CheckADF(deviceCapabilities);

                _canUseDuplex =
                    CheckDuplex(deviceCapabilities);
            }
            catch (Exception e)
            {
                 throw;
            }
        }

    }
}
