using System.Collections.Generic;
using AtlasPacker;
using Newtonsoft.Json;
using UnityEngine;

namespace SpriteLib.JsonData {
    internal class AseJsonCharacter {
        #region 内部类

        internal class _PoseData {
            public string name;
            public int width;
            public int height;

            public META meta;

            public _LayerData[] Aimage;
            public _AimData[] Aaim;

            public _PoseData() {
            }
        }
        
        internal class _AimData {
            public int aim;
            public int repeat = -1;
            public _FrameData[] Aframe;
            public META meta;

            public int FrameCount => Aframe.Length;

            public _AimData() {
            }
        }
        
        internal class _FrameData {
            public string framename;
            public int duration;
            public int framei;
            public List<_LayerData> Alayer = new List<_LayerData>();

            public META meta;

            public _FrameData() {
            }
        }
        
        internal class _GroupData {
            public string name;
            public float alpha = 1;
            public META meta;

            public _GroupData() {
            }
        }
        
        internal class _LayerData : IAtlasRect {
            public string layername;
            public int duration;
            public RectInt posrc;
            public _GroupData groupdata;

            public META meta;
            public string id => layername;
            public Texture tex { get; set; }
            public int x { get; set; }
            public int y { get; set; }
            public int w { get; set; }
            public int h { get; set; }

            public _LayerData() {
            }
        }

        #endregion

        public List<_PoseData> Apose;
        public Texture tx; // 输出纹理
        public int margin = 1;


        /// <summary>
        /// 在指定的framei添加sublayer
        /// </summary>
        /// <param name="Aframe"></param>
        /// <param name="sub_layer"></param>
        /// <param name="framei"></param>
        private static void AssignToFrame(List<_FrameData> Aframe, _LayerData sub_layer, int framei) {
            while (Aframe.Count <= framei) {
                Aframe.Add(null);
            }
            _FrameData frame = Aframe[framei];
            if (frame == null) {
                frame = Aframe[framei] = new _FrameData();
                frame.framei = framei;
            }

            frame.duration = sub_layer.duration;
            frame.Alayer.Add(sub_layer);
        }
        
        /// <summary>
        /// 从ase json构建
        /// </summary>
        /// <param name="Apose_json"></param>
        /// <param name="Apose_png"></param>
        public void FromAseJson(string[] Apose_json, Texture2D[] Apose_png) {
            
            int pose_count = Apose_json.Length;
            // ===========构建asepritedata并构建基本cel、layer、tag结构并pack纹理
            Apose = new List<_PoseData>(pose_count);
            List<IAtlasRect> Auv = new List<IAtlasRect>();
            List<_AimData> Apose_aim_buf = new List<_AimData>();
            List<_FrameData> Apose_frame_buf = new List<_FrameData>();
            List<_LayerData> Apose_image_buf = new List<_LayerData>();
            for (int i = 0; i < pose_count; ++i) {
                AsepriteData pose_data = JsonConvert.DeserializeObject<AsepriteData>(Apose_json[i]);

                Apose_aim_buf.Clear();
                Apose_frame_buf.Clear();
                Apose_image_buf.Clear();
                // ===================pose初始化
                LayerData pose_group_data = pose_data.Meta.Layers.Find(item => item.IsGroup);
                _PoseData pose = new _PoseData();
                pose.name = pose_group_data.Name;
                pose.meta = new META();
                pose.meta.ParseText(pose_group_data.Data);

                // png的宽高
                int png_width = pose_data.Meta.Size.Width;
                int png_height = pose_data.Meta.Size.Height;
                
                // ====================
                foreach (var frame_data in pose_data.Frames) {
                    // 初始化layer
                    // canvas width height
                    pose.width = frame_data.SourceSize.Width;
                    pose.height = frame_data.SourceSize.Height;
                    
                    // layer初始化
                    LayerData layer_meta_data = pose_data.GetLayerData(frame_data.Layername);
                    _LayerData layer = new _LayerData();
                    string frame_meta_data = layer_meta_data.GetCelMetaData(frame_data.Framei);
                    layer.meta = new META();
                    layer.meta.ParseText(frame_meta_data);
                    layer.layername = layer.meta.Get("layer_name", frame_data.Name);
                    layer.tex = Apose_png[i];
                    layer.duration = frame_data.Duration;
                    
                    // layer的group数据
                    _GroupData group = layer.groupdata = new _GroupData();
                    group.name = layer_meta_data.Name;
                    group.meta = new META();
                    group.meta.ParseText(layer_meta_data.Data);
                    group.alpha = layer_meta_data.Opacity / 255f;
                    
                    // uvrect并由左上基点转换为左下基点
                    layer.x = frame_data.Frame.X + margin;
                    layer.y = frame_data.Frame.Y + margin;
                    layer.w = frame_data.Frame.Width - margin * 2;
                    layer.h = frame_data.Frame.Height - margin * 2;
                    layer.y = FixYlt2lb(layer.y, layer.h, png_height); // fix y的位置
                    
                    // posrect由左上基点转换为左下基点
                    layer.posrc = frame_data.SpriteSourceSize.ToRectInt();
                    layer.posrc = FixRcLT2LB(layer.posrc, pose.height);
                    
                    // 初始化layer到frame
                    AssignToFrame(Apose_frame_buf, layer, frame_data.Framei);
                    
                    Apose_image_buf.Add(layer); // 添加到pose的image
                    Auv.Add(layer); // 加入到packuv表
                }
                
                // aim数据
                List<_FrameData> Aaim_frame_buf = new List<_FrameData>();
                foreach (var frametag_data in pose_data.Meta.FrameTags) {
                    // 初始化aimdata
                    _AimData aim = new _AimData();
                    aim.aim = frametag_data.Aim;
                    aim.repeat = frametag_data.Repeat;
                    aim.meta = new META();
                    aim.meta.ParseText(frametag_data.Data);
                    
                    // 添加frame到aim
                    Aaim_frame_buf.Clear();
                    for (int framei = frametag_data.From; framei < frametag_data.To; framei++) {
                        _FrameData frame = Apose_frame_buf[framei];
                        frame.meta = new META();
                        foreach (var layer in frame.Alayer) {
                            frame.meta.Add(layer.meta);
                        }

                        frame.framename = frame.meta.Get("frame_name",
                            pose.name + " " + aim + " @ " + (frame.framei - frametag_data.From));
                        Aaim_frame_buf.Add(frame);
                    }
                    
                    aim.Aframe = Aaim_frame_buf.ToArray();
                    Apose_aim_buf.Add(aim);
                }

                pose.Aaim = Apose_aim_buf.ToArray();
                pose.Aimage = Apose_image_buf.ToArray();
                Apose.Add(pose); // 添加pose
            }
            // pack纹理
            AtlasPacker.AtlasPacker.PackTexture(Auv, out RenderTexture packed_tx, margin, margin);

            tx = packed_tx;
            // =============================详细构建
            // 处理layer和tag，构建为pose sq frame pose
        }
        
        /// <summary>
        /// fix y位置
        /// </summary>
        /// <param name="y"></param>
        /// <param name="h"></param>
        /// <param name="con_height"></param>
        /// <returns></returns>
        private static int FixYlt2lb(int y, int h, int con_height) {
            y = con_height - y - h;
            return y;
        }
        
        /// <summary>
        /// 将rect的位置基准点从lt转换为lb
        /// </summary>
        /// <param name="rc">区域</param>
        /// <param name="con_height">container的height</param>
        /// <returns></returns>
        private static RectInt FixRcLT2LB(RectInt rc, int con_height) {
            rc.y = con_height - rc.y - rc.height;
            return rc;
        }
        
        /// <summary>
        /// string转换为aim
        /// </summary>
        /// <param name="aim"></param>
        /// <param name="def"></param>
        /// <returns></returns>
        private static int ToAim(string aim, int def = -1) {
            if (aim == null) {
                return def;
            }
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
}