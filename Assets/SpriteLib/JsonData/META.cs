using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace SpriteLib.JsonData {
    /// <summary>
    /// 用户数据变量container
    /// </summary>
    internal class META {
        private static Regex _regKeyValue = new Regex("([A-Za-z0-9_]+):([A-Za-z0-9]+)"); // keyValue匹配
        private static Regex _regSplitter = new Regex("[\\s \\t]+"); // 分割用
        private Dictionary<string, string> _Ditem = new Dictionary<string, string>();

        /// <summary>
        /// 转换用户数据
        /// </summary>
        /// <param name="user_data"></param>
        /// <param name="overwrite"></param>
        public META ParseText(string user_data, bool overwrite = false) {
            if (string.IsNullOrEmpty(user_data)) {
                return this;
            }
            string[] Aitem = _regSplitter.Split(user_data);
            for (int i = 0; i < Aitem.Length; i++) {
                Match match = _regKeyValue.Match(Aitem[i]);
                if (match.Success) {
                    string key = match.Groups[1].Value;
                    string value = match.Groups[2].Value;
                    if (_Ditem.ContainsKey(key) && !overwrite) { // no overwrite
                        continue;
                    }
                    _Ditem[key] = value;
                }
            }

            return this;
        }

        /// <summary>
        /// parse一系列
        /// </summary>
        /// <param name="Auser_data"></param>
        /// <param name="overwrite"></param>
        /// <returns></returns>
        public META ParseText(string[] Auser_data, bool overwrite = false) {
            if (Auser_data == null) {
                return this;
            }
            int len = Auser_data.Length;
            for (int i = 0; i < len; i++) {
                ParseText(Auser_data[i], overwrite);
            }
            return this;
        }

        /// <summary>
        /// 从src中添加
        /// </summary>
        /// <param name="src"></param>
        /// <param name="overwrite">是否覆写相同key的item</param>
        /// <returns></returns>
        public META Add(META src, bool overwrite = false) {
            if (src == null) {
                return this;
            }
            Dictionary<string, string> Dsrc = src.GetRawObject();
            foreach (var keyValuePair in Dsrc) {
                Add(keyValuePair.Key, keyValuePair.Value, overwrite);
            }

            return this;
        }

        /// <summary>
        /// 添加一个keyvaluepair
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="overwrite">是否覆写相同key的</param>
        /// <returns></returns>
        public META Add(string key, string value, bool overwrite = false) {
            if (_Ditem.TryGetValue(key, out string _)) {
                if (overwrite) {
                    _Ditem[key] = value;
                }

                return this;
            }

            _Ditem[key] = value;
            return this;
        }

        /// <summary>
        /// 获取一个key
        /// </summary>
        /// <param name="key"></param>
        /// <param name="def"></param>
        /// <returns></returns>
        public string Get(string key, string def = "") {
            if (_Ditem.TryGetValue(key, out string value)) {
                return value;
            }

            return def;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="Aalias"></param>
        /// <param name="def"></param>
        /// <returns></returns>
        public string Get(string[] Aalias, string def = "") {
            int len = Aalias.Length;
            for (int i = 0; i < len; i++) {
                if (_Ditem.TryGetValue(Aalias[i], out string value)) {
                    return value;
                }
            }

            return def;
        }

        /// <summary>
        /// 获取int
        /// </summary>
        /// <param name="key"></param>
        /// <param name="def"></param>
        /// <param name="allow_hex"></param>
        /// <returns></returns>
        public int Get(string key, int def, bool allow_hex = false) {
            if (_Ditem.TryGetValue(key, out string value)) {
                return int.TryParse(value, allow_hex ? NumberStyles.AllowHexSpecifier : NumberStyles.Integer,
                    NumberFormatInfo.InvariantInfo, out int result)
                    ? result
                    : def;
            }

            return def;
        }

        /// <summary>
        /// 获取float
        /// </summary>
        /// <param name="key"></param>
        /// <param name="def"></param>
        /// <returns></returns>
        public float Get(string key, float def) {
            if (_Ditem.TryGetValue(key, out string value)) {
                return float.TryParse(value, NumberStyles.Float, NumberFormatInfo.InvariantInfo, out float result)
                    ? result
                    : def;
            }

            return def;
        }

        /// <summary>
        /// 获取item的rawobj
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, string> GetRawObject() => _Ditem;
    }
}