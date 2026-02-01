using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using System.Configuration;

namespace Iprogs.Matesup.ExchangeProviderAPI.Helpers
{
    public static class HtmlHelpers
    {
        public static bool IsCaptchaEnabled
        {
            get
            {
                var _captchaSetting = ConfigurationManager.AppSettings["CAPTCHAEnabled"];

                bool _isenabled = false;

                if (_captchaSetting != null && bool.TryParse(_captchaSetting, out _isenabled))
                    return _isenabled;

                return true;
            }
        }

        public static bool ThirdPartyLoginEnabled
        {
            get
            {
                var _login = ConfigurationManager.AppSettings["ThirdPartyLoginEnabled"];
                bool _isEnabled = false;
                if (_login != null && bool.TryParse(_login, out _isEnabled))
                    return _isEnabled;

                return false;
            }
        }

        public static bool FacebookLoginEnabled
        {
            get
            {
                var _login = ConfigurationManager.AppSettings["FacebookLoginEnabled"];
                bool _isEnabled = false;
                if (_login != null && bool.TryParse(_login, out _isEnabled))
                    return _isEnabled;

                return false;
            }
        }

        public static bool GoogleLoginEnabled
        {
            get
            {
                var _login = ConfigurationManager.AppSettings["GoogleLoginEnabled"];
                bool _isEnabled = false;
                if (_login != null && bool.TryParse(_login, out _isEnabled))
                    return _isEnabled;

                return false;
            }
        }

        public static bool TwitterLoginEnabled
        {
            get
            {
                var _login = ConfigurationManager.AppSettings["TwitterLoginEnabled"];
                bool _isEnabled = false;
                if (_login != null && bool.TryParse(_login, out _isEnabled))
                    return _isEnabled;

                return false;
            }
        }

        public static bool MicrosoftLoginEnabled
        {
            get
            {
                var _login = ConfigurationManager.AppSettings["MicrosoftLoginEnabled"];
                bool _isEnabled = false;
                if (_login != null && bool.TryParse(_login, out _isEnabled))
                    return _isEnabled;

                return false;
            }
        }
    }
}