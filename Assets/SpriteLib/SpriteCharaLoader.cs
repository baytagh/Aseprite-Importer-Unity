using System;
using System.Collections;
using System.Collections.Generic;
using SpriteLib.JsonData;
using UnityEngine;

namespace SpriteLib {
    /// <summary>
    /// 精灵loader类，精灵必须在sprite editor中切割后导入到此
    /// 此类为单例，挂载到任何一个单例的gameobject上即可
    /// </summary>
    public class SpriteCharaLoader : MonoBehaviour {
        #region 内部类
        
        /// <summary>
        /// pose item对象
        /// </summary>
        [Serializable]
        private struct PoseItem {
            public TextAsset pose_tx;
            public Texture2D pose_png;
        }
        
        /// <summary>
        /// aseprite文件读取
        /// </summary>
        [Serializable]
        private struct AsepriteItem {
            public string title; // character的title
            public PoseItem[] Apose; // pose表
        }

        #endregion

        /*
        [SerializeField]
        public SpriteImgs[] AimgItem; // 单个sprite图片读取

        [SerializeField]
        public SpriteResourceTarget[] AresourceItem; // resource中的sprite文件读取
        */

        [SerializeField]
        private AsepriteItem[] _AasepriteItem; // aseprite文件读取
        
        public const float DEFAULT_PPU = 64f; // 默认的ppu
        public float ppu = DEFAULT_PPU; // 当前的ppu

        private static Dictionary<string, SpriteCharacter> _Dchr; // character列表
        private static List<SpriteCharacter> _AasyncLoading; // 正在异步加载的character
        private static SpriteCharaLoader _loader; // 单例
        public static bool deny_overload = true; // 是否禁止重复加载相同的character
        public static bool no_create_mesh_in_aseprite = false; // 不要在aseprite内创建mesh网格类
        private static Shader _shaderCopyTexture; // 用于copy的texture
        public bool autoFlipX = true; // 自动反转x
        public bool autoFlipY = false; // 自动反转y

        #region 属性方法

        /// <summary>
        /// 用于copy texture的shader
        /// </summary>
        public static Shader ShaderCopyTexture {
            get {
                if (_shaderCopyTexture == null) {
                    _shaderCopyTexture = Shader.Find("Aseprite/JustCopy");
                }

                return _shaderCopyTexture;
            }
            set => _shaderCopyTexture = value;
        }

        #endregion

        #region 加载方法

        /// <summary>
        /// 异步加载character
        /// </summary>
        /// <param name="title"></param>
        /// <param name="Apose">pose配置及pose图形</param>
        /// <param name="auto_flipx"></param>
        /// <param name="auto_flipy"></param>
        /// <param name="ppu"></param>
        /// <returns></returns>
        private static SpriteCharacter LoadCharacterAsync(string title, PoseItem[] Apose, bool auto_flipx = true,
            bool auto_flipy = false, float ppu = DEFAULT_PPU) {
            // 将纹理打包成单个
            AseJsonCharacter chara = new AseJsonCharacter();
            string[] Apose_tx = Helper.ConcatConvert(Apose, item => item.pose_tx.text);
            Texture2D[] Apose_tex = Helper.ConcatConvert(Apose, item => item.pose_png);
            chara.FromAseJson(Apose_tx, Apose_tex); // 处理character数据
            return LoadCharacterAsync(title, chara, SpriteTexture.ConvertTextureArray(new[] { chara.tx }), auto_flipx,
            auto_flipy, ppu);
        }
        
        /// <summary>
        /// 加载chr
        /// </summary>
        /// <param name="title"></param>
        /// <param name="chara"></param>
        /// <param name="Aexternal_png"></param>
        /// <param name="auto_flipx"></param>
        /// <param name="auto_flipy"></param>
        /// <param name="ppu"></param>
        /// <returns></returns>
        internal static SpriteCharacter LoadCharacterAsync(string title, AseJsonCharacter chara, SpriteTexture[] Aexternal_png,
            bool auto_flipx = true, bool auto_flipy = false, float ppu = DEFAULT_PPU) {
            if (_Dchr == null) {
                _Dchr = new Dictionary<string, SpriteCharacter>();
            }

            if (title == "") {
                title = "Character_" + _Dchr.Count;
            }

            if (_Dchr.ContainsKey(title)) {
                Debug.Log("Character " + title + " has already been loaded");
                return null;
            }

            if (!_Dchr.TryGetValue(title, out SpriteCharacter chr)) {
                _Dchr[title] = chr = new SpriteCharacter(title);
            }

            chr.ppu = ppu;
            chr.auto_flipx = auto_flipx;
            chr.auto_flipy = auto_flipy;
            // chr进行asyncload初始
            if (!chr.LoadAsync(chara)) {
                return null;
            }

            chr.AddExternalPng(Aexternal_png); // 添加external png
            return chr;
        }

        /// <summary>
        /// 加载chr
        /// </summary>
        /// <param name="title"></param>
        /// <param name="Apose_tx"></param>
        /// <param name="Aexternal_png"></param>
        /// <param name="auto_flipx"></param>
        /// <param name="auto_flipy"></param>
        /// <param name="ppu"></param>
        /// <returns></returns>
        public static SpriteCharacter LoadCharacterAsync(string title, string[] Apose_tx, SpriteTexture[] Aexternal_png,
            bool auto_flipx = true, bool auto_flipy = false, float ppu = DEFAULT_PPU) {
            if (_Dchr == null) {
                _Dchr = new Dictionary<string, SpriteCharacter>();
            }

            if (title == "") {
                title = "Character_" + _Dchr.Count;
            }

            if (_Dchr.ContainsKey(title)) {
                Debug.Log("Character " + title + " has already been loaded");
                return null;
            }

            if (!_Dchr.TryGetValue(title, out SpriteCharacter chr)) {
                _Dchr[title] = chr = new SpriteCharacter(title);
            }

            chr.ppu = ppu;
            chr.auto_flipx = auto_flipx;
            chr.auto_flipy = auto_flipy;
            // chr进行asyncload初始
            if (!chr.LoadAsync(Apose_tx)) {
                return null;
            }

            chr.AddExternalPng(Aexternal_png); // 添加external png
            return chr;
        }

        #endregion

        #region chara

        /// <summary>
        /// 添加一个character
        /// </summary>
        /// <param name="schr"></param>
        public static void AssignCharacter(SpriteCharacter schr) {
            if (_Dchr == null) {
                _Dchr = new Dictionary<string, SpriteCharacter>();
            }

            if (_Dchr.ContainsKey(schr.title)) {
                return;
            }

            _Dchr[schr.title] = schr;
        }
        
        /// <summary>
        /// 根据title获取character
        /// </summary>
        /// <param name="title"></param>
        /// <returns></returns>
        public static SpriteCharacter GetCharacter(string title) {
            if (_Dchr == null || title == null || title == "") {
                return null;
            }

            SpriteCharacter chr;
            return _Dchr.TryGetValue(title, out chr) ? chr : null;
        }

        /// <summary>
        /// 对指定title的character进行dispose
        /// </summary>
        /// <param name="title"></param>
        /// <param name="dispose_image"></param>
        /// <returns></returns>
        public static SpriteCharacter DisposeCharacter(string title, bool dispose_image = true) {
            SpriteCharacter character = GetCharacter(title);
            if (character != null) {
                _Dchr.Remove(title);
                character.Destruct(!dispose_image);
            }

            return character;
        }

        /// <summary>
        /// 根据chr实例初始化加载进程
        /// </summary>
        /// <param name="schr"></param>
        public static void AddCharacterLoadAsync(SpriteCharacter schr) {
            if (_AasyncLoading == null) {
                _AasyncLoading = new List<SpriteCharacter>(1);
                _AasyncLoading.Add(schr);
                if (_loader == null) {
                    Camera main = Camera.main;
                    _loader = (main == null ? new GameObject("__aseprite_loader") : main.gameObject)
                        .AddComponent<SpriteCharaLoader>();
                }

                _loader.enabled = true;
                _loader.StartCoroutine("LoadProgressCoroutine");
            }
            else {
                if (_AasyncLoading.IndexOf(schr) != -1) {
                    return;
                }

                _AasyncLoading.Add(schr);
            }
        }

        #endregion

        /// <summary>
        /// 加载文件时的coroutine
        /// </summary>
        /// <returns></returns>
        private IEnumerator LoadProgressCoroutine() {
            yield return null; // 返回一帧

            // 遍历异步加载的列表
            for (int i = 0; i < _AasyncLoading.Count; i++) {
                SpriteCharacter chr = _AasyncLoading[i];
                if (chr != null) {
                    if (chr.LoadAsyncProgress()) {
                        // 以每个角色为异步加载的单元
                        _AasyncLoading[i] = null;
                        yield return null;
                    }
                }
            }

            _AasyncLoading = null;
            _loader.enabled = false;
        }
        
        private void Awake() {
            // 单例模式初始化
            if (_loader != null) {
                Destroy(this);
                return;
            }

            _loader = this;

            // Aseprite文件读取
            if (_AasepriteItem != null) {
                if (_AasepriteItem.Length != 0) {
                    int len = _AasepriteItem.Length;
                    for (int i = 0; i < len; i++) {
                        AsepriteItem item = _AasepriteItem[i];
                        if (deny_overload && GetCharacter(item.title) != null) {
                            Debug.Log("Character \"" + item.title + "\" 已经被加载了");
                        }
                        else if (item.Apose.Length > 0) {
                            LoadCharacterAsync(item.title, item.Apose, autoFlipX, autoFlipY, ppu);
                        }
                        else {
                            Debug.Log("Character \"" + item.title + "\" 内并没有pose资源");
                        }
                    }
                }
                // 读取完成
                _AasepriteItem = null;
            }
            
            enabled = false;
        }
    }
}