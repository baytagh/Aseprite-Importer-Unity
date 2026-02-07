using Newtonsoft.Json;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using AtlasPacker;
using UnityEngine;

namespace SpriteLib.JsonData {
    internal static class AseJsonExt {


    }
    
    [System.Serializable]
    internal class AsepriteData {
        [JsonProperty("frames")]
        public List<FrameData> Frames;

        [JsonProperty("meta")]
        public MetaData Meta;

        public int PngWidth => Meta.Size.Width;
        
        public int PngHeight => Meta.Size.Height;

        /// <summary>
        /// 获取tag数据
        /// </summary>
        /// <param name="tagname"></param>
        /// <returns></returns>
        public FrameTag GetTagData(string tagname) {
            return Meta.FrameTags.Find(item => item.Name == tagname);
        }

        /// <summary>
        /// 获取layerdata
        /// </summary>
        /// <param name="layername"></param>
        /// <returns></returns>
        public LayerData GetLayerData(string layername) {
            return Meta.Layers.Find(item => item.Name == layername);
        }

        /// <summary>
        /// 获取frm
        /// </summary>
        /// <param name="layername"></param>
        /// <param name="tagname"></param>
        /// <param name="framei"></param>
        /// <returns></returns>
        public FrameData GetFrameData(string layername, string tagname, int framei) {
            foreach (var frameData in Frames) {
                if (frameData.Layername != layername || frameData.Tagname != tagname || frameData.Framei != framei) {
                    continue;
                }
                return frameData;
            }
            return null;
        }

        /// <summary>
        /// 获取frame的meta数据
        /// </summary>
        /// <param name="layername"></param>
        /// <param name="tagname"></param>
        /// <param name="framei"></param>
        /// <returns></returns>
        public string GetFrameMeta(string layername, string tagname, int framei) {
            LayerData layerData = Meta.Layers.Find(layer => layer.Name == layername);
            if (layerData == null) {
                return null;
            }

            CelData celData = layerData.Cels.Find(cel => cel.Frame == framei);
            if (celData == null) {
                return null;
            }
            return celData.Data;
        }
    }

    #region Frame Data

    /// <summary>
    /// aseprite的单个cel数据
    /// </summary>
    [System.Serializable]
    internal class FrameData {
        [JsonProperty("filename")]
        public string Name;
        
        [JsonProperty("frame")]
        public SpriteRect Frame;

        [JsonProperty("rotated")]
        public bool Rotated;

        [JsonProperty("trimmed")]
        public bool Trimmed;

        [JsonProperty("spriteSourceSize")]
        public SpriteRect SpriteSourceSize;

        [JsonProperty("sourceSize")]
        public SpriteSize SourceSize;

        [JsonProperty("duration")]
        public int Duration;
        
        public static Regex reg_layer = new Regex(@" *\@\(([\w_]+)\) *"); // @(layer)
        public static Regex reg_tag = new Regex(@" *\#\(([\w_]+)\) *"); // #(tag)
        public static Regex reg_frame_i = new Regex(@" *\$\(([\w_]+)\) *"); // $(framei)

        
        /// <summary>
        /// 从frm data获取layername
        /// </summary>
        /// <param name="this"></param>
        /// <returns></returns>
        public string Layername {
            get {
                Match match = reg_layer.Match(Name);
                return match.Success ? match.Groups[1].Value : null;
            } 
        }

        /// <summary>
        /// 从frm data获取tag name
        /// </summary>
        /// <param name="this"></param>
        /// <returns></returns>
        public string Tagname {
            get {
                Match match = reg_tag.Match(Name);
                return match.Success ? match.Groups[1].Value : null;
            }
        }

        /// <summary>
        /// 从frm data获取frame i
        /// </summary>
        /// <param name="this"></param>
        /// <returns></returns>
        public int Framei {
            get {
                Match match = reg_frame_i.Match(Name);
                return match.Success ? int.Parse(match.Groups[1].Value) : -1;
            }
        }
    }

    [System.Serializable]
    internal class SpriteRect {
        [JsonProperty("x")]
        public int X;

        [JsonProperty("y")]
        public int Y;

        [JsonProperty("w")]
        public int Width;

        [JsonProperty("h")]
        public int Height;
        
        public RectInt ToRectInt() => new RectInt(X, Y, Width, Height);
    }

    [System.Serializable]
    internal class SpriteSize {
        [JsonProperty("w")]
        public int Width;

        [JsonProperty("h")]
        public int Height;
    }

    #endregion

    #region Meta Data

    [System.Serializable]
    internal class MetaData {
        [JsonProperty("app")]
        public string App;

        [JsonProperty("version")]
        public string Version;

        [JsonProperty("image")]
        public string ImageName;

        [JsonProperty("format")]
        public string Format;

        /// <summary>
        /// 图形的size
        /// </summary>
        [JsonProperty("size")]
        public SpriteSize Size;

        /// <summary>
        /// 图形缩放
        /// </summary>
        [JsonProperty("scale")]
        private string _scale;

        [JsonProperty("frameTags")]
        public List<FrameTag> FrameTags;

        [JsonProperty("layers")]
        public List<LayerData> Layers;

        [JsonProperty("slices")]
        public List<object> Slices; // 根据你的示例为空数组

        /// <summary>
        /// float 缩放
        /// </summary>
        public float Scale => float.TryParse(_scale, out float result) ? result : 1f;
    }

    [System.Serializable]
    internal class FrameTag {
        [JsonProperty("name")]
        public string Name;

        [JsonProperty("from")]
        public int From;

        [JsonProperty("to")]
        public int To;

        [JsonProperty("direction")]
        public string Direction;

        /// <summary>
        /// 重复次数
        /// </summary>
        [JsonProperty("repeat")]
        private string _repeat;

        [JsonProperty("color")]
        public string Color;

        [JsonProperty("data")]
        public string Data; // 根据你的示例是字符串类型

        /// <summary>
        /// 获取tag的aim
        /// </summary>
        public int Aim => ToAim(Name);

        /// <summary>
        /// frame数
        /// </summary>
        public int FrameCount => To - From;

        /// <summary>
        /// repeat数
        /// </summary>
        public int Repeat => int.TryParse(_repeat, out int result) ? result : -1;

        /// <summary>
        /// string转换为aim
        /// </summary>
        /// <param name="aim"></param>
        /// <param name="def"></param>
        /// <returns></returns>
        private static int ToAim(string aim, int def = 0) {
            switch (aim.ToUpper()) {
                case "0": case "L" : case "LEFT":
                    return 0;
                case "1": case "T" : case "TOP":
                    return 1;
                case "2": case "R": case "RIGHT":
                    return 2;
                case "3": case "B": case "BOTTOM":
                    return 3;
                case "4": case "LT": case "LEFTTOP":
                    return 4;
                case "5": case "RT": case "RIGHTTOP":
                    return 5;
                case "6": case "LB": case "LEFTBOTTOM":
                    return 6;
                case "7": case "RB": case "RIGHTBOTTOM":
                    return 7;
                default:
                    return def;
            }
        }
    }

    [System.Serializable]
    internal class LayerData {
        [JsonProperty("name")]
        public string Name;

        [JsonProperty("group")]
        public string Group; // 可能为 null

        [JsonProperty("opacity")]
        public int Opacity;

        [JsonProperty("blendMode")]
        public string BlendMode;

        [JsonProperty("data")]
        public string Data;

        [JsonProperty("cels")]
        public List<CelData> Cels;
        
        /// <summary>
        /// layer为group，在一个asepritedata中应该只有一个group
        /// </summary>
        public bool IsGroup => Group == null;

        /// <summary>
        /// 获取指定cel的metadata
        /// </summary>
        /// <param name="framei"></param>
        /// <returns></returns>
        public string GetCelMetaData(int framei) {
            if (Cels == null) {
                return null;
            }

            CelData cel_meta_data = Cels.Find(item => item.Frame == framei);
            return cel_meta_data == null ? null : cel_meta_data.Data;
        }
    }

    [System.Serializable]
    internal class CelData {
        [JsonProperty("frame")]
        public int Frame;

        [JsonProperty("data")]
        public string Data;
    }

    #endregion
}