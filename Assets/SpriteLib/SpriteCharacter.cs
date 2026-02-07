using System;
using System.Collections.Generic;
using System.Text;
using AtlasPacker;
using Newtonsoft.Json;
using SpriteLib.JsonData;
using UnityEngine;

namespace SpriteLib {
    /// <summary>
    /// sprite封装角色
    /// </summary>
    public class SpriteCharacter {
        public string title = ""; // character title
        public const string CHARACTER_DIR = "aseprite_character/"; // character dir
        public const float DEFAULT_SIZE_WH = 64f;

        public SpritePose[] Apose; // 姿态数组
        public bool auto_flipx = true; // 是否自动xflip
        public bool auto_flipy = false; // 是否自动yflip
        private Dictionary<string, SpriteImage> _Dimg;
        private SpritePartsInfo[] _Aparts_info; // partsinfo表
        private SpriteTexture[] _Aexternal_texture; // 纹理表
        
        private AseJsonCharacter _chara_for_load; // 待加载的chara
        
        private int _load_image_count = -1;
        private int _load_image_i;
        
        public float ppu = SpriteCharaLoader.DEFAULT_PPU; // character的ppu
        
        private bool _load_completed; // 仅限异步加载时的完成标志
        private byte _load_type_byte; // 已加载的类型
        private const int RESOURCE_LOAD = 1; // resource加载
        private const int IMAGE_LOAD = 1 << 1; // image加载
        private const int ASEPRITE_LOAD = 1 << 2; // aseprite加载

        /// <summary>
        /// 比较器
        /// </summary>
        public static Comparison<SpriteCharacter> Compare = (ca, cb) =>
            !(ca.title == cb.title) ? string.Compare(ca.title, cb.title) : 0;

        #region ctor

        public SpriteCharacter(string title) {
            Apose = new SpritePose[0];
            this.title = title;
            _Dimg = new Dictionary<string, SpriteImage>();
            // ppu = SpriteLoader.loader.ppu;
            SpriteCharaLoader.AssignCharacter(this);
        }

        #endregion

        #region 加载方法

        /// <summary>
        /// 当加载完成后返回true
        /// </summary>
        /// <returns></returns>
        internal bool LoadAsyncProgress() {
            if (SpriteCharaLoader.deny_overload && (_load_type_byte & ASEPRITE_LOAD) != 0) {
                // 判断aseprite load
                return false;
            }
            _load_completed = false;
            
            List<AseJsonCharacter._PoseData> Apose_data = _chara_for_load.Apose;

            int len = Apose_data.Count;
            List<IAtlasRect> atlas_rects = new List<IAtlasRect>();
            // assign图形信息及纹理信息
            for (int i = 0; i < len; i++) {
                if (Apose_data[i] == null) {
                    continue;
                }
                AseJsonCharacter._PoseData pose_file = Apose_data[i];
                atlas_rects.AddRange(pose_file.Aimage);
            }

            // atlas加载
            SpriteImgAtlas.LoadAtlasStack(_chara_for_load, atlas_rects, this);
            
            // 遍历所有的pose进行加载
            for (int i = 0; i < len; i++) {
                if (Apose_data[i] == null) {
                    continue;
                }

                AseJsonCharacter._PoseData pose_data = Apose_data[i];
                try {
                    // ============================实际读取

                    // 创建姿势
                    SpritePose pose = new SpritePose(this, pose_data.name);
                    Array.Resize(ref Apose, Apose.Length + 1);
                    Apose[Apose.Length - 1] = pose;
                    // pose读取file
                    pose.LoadSequenceA(pose_data);
                    // 当没有group的aseprite layer作为pose时，说明是一系列的image图片
                }
                catch (Exception e) {
                    CallError($"character {title} 读取错误" + e);
                    return true;
                }
            }

            _chara_for_load = null; // 读取完成
            _load_completed = true;
            _load_type_byte |= ASEPRITE_LOAD;
            return true;
        }
        
        /// <summary>
        /// 异步加载aseprite的pose
        /// </summary>
        /// <param name="chara"></param>
        /// <returns></returns>
        internal bool LoadAsync(AseJsonCharacter chara) {
            _load_completed = false; // 设置正在加载中
            // 添加待加载的pose
            _chara_for_load = chara;
            // stack加载
            SpriteCharaLoader.AddCharacterLoadAsync(this);
            return true;
        }

        /// <summary>
        /// 异步加载aseprite的pose
        /// </summary>
        /// <param name="Apose_tx"></param>
        /// <returns></returns>
        public bool LoadAsync(string[] Apose_tx) {
            _load_completed = false; // 设置正在加载中
            // 添加待加载的pose
            StackTextAsset(Apose_tx);
            // stack加载
            SpriteCharaLoader.AddCharacterLoadAsync(this);
            return true;
        }
        
        /// <summary>
        /// 加载external texture
        /// </summary>
        /// <param name="satlas"></param>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <returns></returns>
        public SpriteTexture LoadExternalPng(SpriteImgAtlas satlas, int width, int height) {
            SpriteTexture tex = _Aexternal_texture[_load_image_i];
            tex.AssignSize(width, height);
            return tex;
        }

        /// <summary>
        /// 入栈textasset
        /// </summary>
        /// <param name="Apose_tx"></param>
        private void StackTextAsset(string[] Apose_tx) {
            // todo
        }
        
        #endregion

        #region 获取pose

        /// <summary>
        /// 根据posetitle返回对应的pose
        /// </summary>
        /// <param name="title"></param>
        /// <returns></returns>
        public SpritePose GetPoseByName(string title) {
            for (int i = Apose.Length - 1; i >= 0; i--) {
                if (Apose[i].title == title) {
                    return Apose[i];
                }
            }

            return null;
        }

        /// <summary>
        /// 根据posetitle获取pose
        /// </summary>
        /// <param name="stb"></param>
        /// <param name="char_index"></param>
        /// <param name="char_length"></param>
        /// <returns></returns>
        public SpritePose GetPoseByName(StringBuilder stb, int char_index = 0, int char_length = -1) {
            if (char_length < 0) {
                char_length = stb.Length - char_index;
            }

            for (int i = Apose.Length - 1; i >= 0; i--) {
                if (Helper.IsSame(stb, Apose[i].title, char_index, char_length)) {
                    return Apose[i];
                }
            }

            return null;
        }

        /// <summary>
        /// 获取pose
        /// </summary>
        /// <param name="i"></param>
        /// <returns></returns>
        public SpritePose GetPose(int i) => !Helper.BetweenCO(i, 0, Apose.Length) ? null : Apose[i];

        /// <summary>
        /// 获取pose的index
        /// </summary>
        /// <param name="pose"></param>
        /// <returns></returns>
        public int GetIndex(SpritePose pose) {
            for (int i = Apose.Length - 1; i >= 0; i--) {
                if (Apose[i] == pose) {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>
        /// 获取pose数组
        /// </summary>
        /// <returns></returns>
        public SpritePose[] GetAPose() => Apose;

        #endregion

        #region 获取image

        /// <summary>
        /// 获取img
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public SpriteImage GetImgByName(string name) => _Dimg.TryGetValue(name, out SpriteImage img) ? img : null;

        /// <summary>
        /// 获取character内的image字典
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, SpriteImage> GetRawImage() => _Dimg;

        /// <summary>
        /// 添加external纹理
        /// </summary>
        /// <param name="Atx"></param>
        /// <returns></returns>
        internal SpriteCharacter AddExternalPng(SpriteTexture[] Atx) {
            if (Atx == null) {
                return this;
            }

            int len = Atx.Length;
            int id = 0;
            if (_Aexternal_texture == null) {
                _Aexternal_texture = new SpriteTexture[len];
            }
            else {
                id = _Aexternal_texture.Length;
                Array.Resize(ref _Aexternal_texture, len + id);
            }

            for (int i = 0; i < len; i++) {
                _Aexternal_texture[id++] = Atx[i];
            }
            return this;
        }
        
        /// <summary>
        /// 绑定一个image
        /// </summary>
        /// <param name="img"></param>
        public void AssignImage(SpriteImage img) => _Dimg[img.name] = img;
        
        #endregion

        /// <summary>
        /// pose的数量
        /// </summary>
        /// <returns></returns>
        public int CountPoses() => Apose.Length;

        /// <summary>
        /// 正在loading
        /// </summary>
        /// <returns></returns>
        public bool IsLoading() => _chara_for_load != null && !_load_completed;

        /// <summary>
        /// 是否读取完成
        /// </summary>
        /// <returns></returns>
        public bool IsLoadCompleted() => _load_completed;
        
        /// <summary>
        /// error occur
        /// </summary>
        /// <param name="text"></param>
        private void CallError(string text = "") {
            Debug.LogError(text);
            Close();
        }

        /// <summary>
        /// 结束async load
        /// </summary>
        public void LoadAbort() {
            if (!IsLoading()) {
                return;
            }
            CallError("aborted");
        }

        /// <summary>
        /// close load
        /// </summary>
        public void Close() {
            
        }
        
        /// <summary>
        /// on destroy
        /// </summary>
        /// <param name="no_dispose_image"></param>
        public void Destruct(bool no_dispose_image = false) {
            if (!no_dispose_image) {
                foreach (var keyValuePair in _Dimg) {
                    keyValuePair.Value.Destruct();
                }

                _Dimg.Clear();
            }

            LoadAbort();
            Close();
        }
    }
}