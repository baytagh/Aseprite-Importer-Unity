using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace SpriteLib {
    public static class Helper {
        #region 文件方法

        public static string ReadText(string fullpath, bool no_logerr = false) {
            string str = "";
            try {
                using (StreamReader sr = new StreamReader(fullpath, Encoding.UTF8)) {
                    str = sr.ReadToEnd();
                    // sr.Close(); // 使用using时不用进行Close，会自动释放
                }
            }
            catch (Exception e) {
                // throw; // 比较保险的抛异常方式
            }

            return str;
        }

        /// <summary>
        /// 读取streamingAssetsPath路径下的文本文件的数据
        /// </summary>
        /// <param name="path"></param>
        /// <param name="no_logerr"></param>
        /// <returns>返回读取结果</returns>
        public static string ReadStreamingText(string path, bool no_logerr = false) {
            string str = "";
            try {
                using (StreamReader sr = new StreamReader(Path.Combine(Application.streamingAssetsPath, path),
                           Encoding.UTF8)) {
                    str = sr.ReadToEnd();
                    // sr.Close(); // 使用using时不用进行Close，会自动释放
                }
            }
            catch (Exception e) {
                // throw; // 比较保险的抛异常方式
            }

            return str;
        }

        /// <summary>
        /// 判断相等
        /// </summary>
        /// <param name="sa"></param>
        /// <param name="sb"></param>
        /// <returns></returns>
        public static bool IsSame(string sa, string sb) => sa == sb;

        /// <summary>
        /// 判断相等
        /// </summary>
        /// <param name="stb"></param>
        /// <param name="sb"></param>
        /// <param name="char_index"></param>
        /// <param name="char_length"></param>
        /// <returns></returns>
        public static bool IsSame(StringBuilder stb, string sb, int char_index = 0, int char_length = -1) {
            if (char_length < 0) {
                char_length = stb.Length - char_index;
            }

            if (char_length != sb.Length) {
                return false;
            }

            for (int i = 0; i < char_length; i++) {
                if (stb[char_index++] != sb[i]) {
                    return false;
                }
            }

            return true;
        }

        #endregion

        #region 数学常量

        public const float PI = 3.14_159_265f;
        public const float PIr = 0.31_830_9886f;
        public const double PId = 3.14_159_265_358_979_32;
        public const float PI1_2 = 1.57_079_633f;
        public const float PI1_4 = 0.78_539_816f;
        public const float PI2_3 = 2.09_439_510f;
        public const float PI3_4 = 2.35_619_450f;
        public const float PI4_3 = 4.18_879_020f;
        public const float PI3_2 = PI + PI1_2;
        public const float PI2 = 6.28_318_531f;
        public const float E = 2.71_828_183f; // 自然常数e
        public const float SQRT2 = 1.41_421_356f;
        public const float SQRT3 = 1.73_205_081f;
        public const float LOGE2 = 0.69_314_718f; // loge2
        public const float TAN_22_5 = 0.41_421_356f;
        public const float TAN_45 = 1f;
        public const float TAN_67_5 = 2.41_421_356f;
        public const float Rad2Deg = 57.2_957_77f;
        public const float Deg2Rad = 0.01_745_329_2f;

        #endregion

        #region 数学方法

        public static int IntC(float value) => Mathf.CeilToInt(value);
        
        public static int IntR(float value) => Mathf.RoundToInt(value);

        public static int IntF(float value) => Mathf.FloorToInt(value);

        public static long Min(long a, long b) => a <= b ? a : b;
        
        public static double Min(double a, double b) => a <= b ? a : b;
        
        public static float Min(float a, float b) => a <= b ? a : b;
        
        public static int Min(int a, int b) => a <= b ? a : b;
        
        public static ulong Min(ulong a, ulong b) => a <= b ? a : b;
        
        public static uint Min(uint a, uint b) => a <= b ? a : b;
        
        public static ushort Min(ushort a, ushort b) => a <= b ? a : b;
        
        public static byte Min(byte a, byte b) => a <= b ? a : b;
        
        public static long Max(long a, long b) => a > b ? a : b;
        
        public static double Max(double a, double b) => a > b ? a : b;
        
        public static float Max(float a, float b) => a > b ? a : b;
        
        public static int Max(int a, int b) => a > b ? a : b;
        
        public static ulong Max(ulong a, ulong b) => a > b ? a : b;
        
        public static uint Max(uint a, uint b) => a > b ? a : b;
        
        public static ushort Max(ushort a, ushort b) => a > b ? a : b;
        
        public static byte Max(byte a, byte b) => a > b ? a : b;

        /// <summary>
        /// 开区间的between
        /// </summary>
        /// <param name="value"></param>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static bool BetweenO(float value, float left, float right) => left < value && value < right;

        public static bool BetweenO(int value, int left, int right) => left < value && value < right;

        /// <summary>
        /// 闭区间between
        /// </summary>
        /// <param name="value"></param>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static bool BetweenC(float value, float left, float right) => left <= value && value <= right;

        public static bool BetweenC(int value, int left, int right) => left <= value && value <= right;

        /// <summary>
        /// 左开右闭的between
        /// </summary>
        /// <param name="value"></param>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static bool BetweenOC(float value, float left, float right) => left < value && value <= right;

        public static bool BetweenOC(int value, int left, int right) => left < value && value <= right;

        /// <summary>
        /// 左闭右开的between
        /// </summary>
        /// <param name="value"></param>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static bool BetweenCO(float value, float left, float right) => left <= value && value < right;

        public static bool BetweenCO(int value, int left, int right) => left <= value && value < right;

        /// <summary>
        /// 限定值范围
        /// </summary>
        /// <param name="value"></param>
        /// <param name="min">下界</param>
        /// <param name="max">上界</param>
        /// <returns></returns>
        public static float Clamp(float value, float min, float max) => Max(min, Min(value, max));

        /// <summary>
        /// 限定值范围，范围不合法min>max时返回两者中间值
        /// </summary>
        /// <param name="value"></param>
        /// <param name="min"></param>
        /// <param name="max"></param>
        /// <returns></returns>
        public static float ClampH(float value, float min, float max) =>
            min <= max ? Max(min, Min(value, max)) : (min + max) * 0.5f;

        public static double Clamp(double value, double min, double max) => Max(min, Min(value, max));
        
        public static int Clamp(int value, int min, int max) => Max(min, Min(value, max));
        
        public static uint Clamp(uint value, uint min, uint max) => Max(min, Min(value, max));

        /// <summary>
        /// 限定值到0~1
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static float Clamp1(float value) => Max(0f, Min(value, 1f));

        public static int Clamp1(int value) => Max(0, Min(value, 1));
        
        public static double Clamp1(double value) => Max(0.0, Min(value, 1.0));

        #endregion

        #region 一维区间方法

        /// <summary>
        /// 判断两个一维区间是否有重叠
        /// </summary>
        /// <param name="l1">区间1的左</param>
        /// <param name="r1">区间1的右</param>
        /// <param name="l2"></param>
        /// <param name="r2"></param>
        /// <param name="expand"></param>
        /// <returns></returns>
        public static bool IsCovering(float l1, float r1, float l2, float r2, float expand = 0f) {
            if (expand != 0f) {
                float mid = (l1 + r1) / 2f;
                l1 = Min(l1 - expand, mid);
                r1 = Max(r1 + expand, mid);
            }

            // 当l1 r1区间长度小于l2 r2时交换两个区间参数，使l1 r1这个区间为更宽的区间
            if (r1 - l1 < r2 - l2) {
                double templ = l1;
                l1 = l2;
                l2 = (float)templ;
                double tempr = r1;
                r1 = r2;
                r2 = (float)tempr;
            }

            return BetweenCO(l2, l1, r1) || BetweenOC(r2, l1, r1);
        }

        /// <summary>
        /// 判断区间的包含关系
        /// </summary>
        /// <param name="l1"></param>
        /// <param name="r1"></param>
        /// <param name="l2"></param>
        /// <param name="r2"></param>
        /// <param name="expand"></param>
        /// <returns>true， 1包含2</returns>
        public static bool IsContaining(float l1, float r1, float l2, float r2, float expand = 0f) {
            if (expand != 0f) {
                float mid = (l1 + r1) / 2f; // 防止当expand为负数时出现区间倒置
                l1 = Min(l1 - expand, mid);
                r1 = Max(r1 + expand, mid);
            }

            return BetweenCO(l2, l1, r1) && (l2 == r2 || BetweenOC(r2, l1, r1));
        }

        #endregion

        #region dict

        /// <summary>
        /// 将dict的key打包为数组
        /// </summary>
        /// <param name="dict"></param>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="T2"></typeparam>
        /// <returns></returns>
        public static T[] ObjKeys<T, T2>(Dictionary<T, T2> dict) {
            T[] ret = new T[dict.Count];
            int i = 0;
            foreach (var keyValuePair in dict) {
                ret[i++] = keyValuePair.Key;
            }

            return ret;
        }

        /// <summary>
        /// 整合value
        /// </summary>
        /// <param name="dict"></param>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="T2"></typeparam>
        /// <returns></returns>
        public static T2[] ObjValues<T, T2>(Dictionary<T, T2> dict) {
            T2[] ret = new T2[dict.Count];
            int i = 0;
            foreach (var keyValuePair in dict) {
                ret[i++] = keyValuePair.Value;
            }

            return ret;
        }

        #endregion

        #region Array方法

        /// <summary>
        /// 校验添加
        /// </summary>
        /// <param name="arr"></param>
        /// <param name="value"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static bool PushIdentical<T>(IList<T> arr, T value) {
            // 判定存在
            if (arr.IndexOf(value) != -1) {
                return false;
            }
            arr.Add(value);
            return true;
        }
        
        /// <summary>
        /// 创建一个新数组用于链接两个数组，不改变原有数组
        /// </summary>
        /// <param name="src">源数组</param>
        /// <param name="add">追加的数组</param>
        /// <param name="src_len">源数组需要复制的长度</param>
        /// <param name="add_len">add数组需要复制的长度</param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static T[] Concat<T>(T[] src, T[] add = null, int src_len = -1, int add_len = -1) {
            T[] destination;
            src_len = src_len <= 0 ? src.Length : src_len;
            if (add == null) {
                destination = new T[src_len];
                Array.Copy(src, 0, destination, 0, src_len);
                return destination;
            }

            add_len = add_len <= 0 ? add.Length : add_len;
            destination = new T[src_len + add_len];
            Array.Copy(src, 0, destination, 0, src_len);
            Array.Copy(add, 0, destination, src_len, add_len);
            return destination;
        }
        
        /// <summary>
        /// func转换
        /// </summary>
        /// <param name="arr"></param>
        /// <param name="fn"></param>
        /// <typeparam name="TIn"></typeparam>
        /// <typeparam name="TOut"></typeparam>
        /// <returns></returns>
        public static TOut[] ConcatConvert<TIn, TOut>(TIn[] arr, Func<TIn, TOut> fn) {
            int len = arr.Length;
            TOut[] dst = new TOut[len];
            for (int i = 0; i < len; i++) {
                dst[i] = fn(arr[i]);
            }
            return dst;
        }

        #endregion
    }
}