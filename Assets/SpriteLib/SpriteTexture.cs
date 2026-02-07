using System;
using System.Collections.Generic;
using System.IO;
using AtlasPacker;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SpriteLib {
    /// <summary>
    /// texture封装
    /// </summary>
    public class SpriteTexture {
        [Obsolete("不要使用resources读取纹理")]
        public string texture_path; // 外部图片的resources path
        private int _input_width; // 使用中的width
        private int _input_height;
        private int _source_width; // 源图片的width
        private int _source_height;
        public float scale = 1f; // 相对于源width尺寸的缩放比率
        private bool _do_not_destruct; // 不要destruct
        private static Material _renderCopyMtr; // 用于copy texture
        private static List<string> _Adirty_path; // 待加载的path
        public const string IMAGE_EXT = ".png";

        // =======================atlas用
        private RectAtlasTexture _atlas_texture;
        private MeshDrawer _mesh_buf;
        private Material _mtr_buf;
        
        #region 属性方法

        /// <summary>
        /// 纹理名称
        /// </summary>
        public string Name => image.name;

        /// <summary>
        /// 源image
        /// </summary>
        public Texture image {
            get;
            private set;
        }

        /// <summary>
        /// 图形的原始width
        /// </summary>
        public int Width => _source_width == 0 ? _input_width : _source_width;
        
        /// <summary>
        /// 图形的原始height
        /// </summary>
        public int Height => _source_height == 0 ? _input_height : _source_height;
        
        /// <summary>
        /// 输入的width
        /// </summary>
        public int InputWidth => _input_width == 0 ? _source_width : _input_width;
        
        /// <summary>
        /// 输入的height
        /// </summary>
        public int InputHeight => _input_height == 0 ? _source_height : _input_height;

        /// <summary>
        /// 纹理的dirty flag
        /// </summary>
        [Obsolete("不要使用resources读取纹理")]
        public bool DirtyFlag {
            get => texture_path != null && _Adirty_path != null && _Adirty_path.IndexOf(texture_path) >= 0;
            set {
                if (texture_path == null || value == DirtyFlag) {
                    return;
                }

                if (value) {
                    if (_Adirty_path == null) {
                        _Adirty_path = new List<string>(1);
                    }
                    _Adirty_path.Add(texture_path);
                }
                else {
                    if (_Adirty_path == null) {
                        return;
                    }

                    _Adirty_path.Remove(texture_path);
                }
            }
        }
        
        #endregion

        #region ctor

        public SpriteTexture(Texture tx) => AssignTexture(tx);
        
        #endregion

        /// <summary>
        /// assignsize
        /// </summary>
        /// <param name="iw"></param>
        /// <param name="ih"></param>
        /// <returns></returns>
        public SpriteTexture AssignSize(int iw, int ih) {
            _input_width = iw;
            _input_height = ih;
            if (_source_width != 0 && _source_height != 0) {
                scale = _input_width / (float)_source_width;
            }

            return this;
        }

        /// <summary>
        /// 绑定texture
        /// </summary>
        /// <param name="tx"></param>
        /// <param name="do_not_destruct"></param>
        /// <returns></returns>
        public Texture AssignTexture(Texture tx, bool do_not_destruct = false) {
            if (tx != null) {
                image = tx;
                _source_width = image.width; // 图片的原始的宽度高度
                _source_height = image.height;
                if (_input_width != 0 && _input_height != 0) {
                    scale = _input_width / (float)_source_width;
                }

                _do_not_destruct = do_not_destruct;
            }

            return image;
        }

        /// <summary>
        /// 卸载texture
        /// </summary>
        /// <param name="only_external"></param>
        public void Unload(bool only_external = false) {
            if (image == null || only_external && texture_path == null) {
                return;
            }

            // 输入为0且源非0
            if (_input_width == 0 && _source_width != 0) {
                _input_width = _source_width;
                _input_height = _source_height;
            }

            if (!_do_not_destruct) {
                if (image is RenderTexture) { // rtx纹理进行release
                    ((RenderTexture)image).Release(); // 释放rtx
                }

                try {
                    Object.DestroyImmediate(image); // 立即destroy
                }
                catch (Exception e) {
                }
            }

            _do_not_destruct = false;
            image = null;
        }

        /// <summary>
        /// 将外部的texture数组全部转换为spritetexture
        /// </summary>
        /// <param name="Atx"></param>
        /// <returns></returns>
        public static SpriteTexture[] ConvertTextureArray(Texture[] Atx) {
            if (Atx == null) {
                return null;
            }

            int len = Atx.Length;
            SpriteTexture[] AspriteTx = new SpriteTexture[len];
            for (int i = 0; i < len; i++) {
                // 遍历并构造spritetexture
                AspriteTx[i] = new SpriteTexture(Atx[i]);
            }

            return AspriteTx;
        }

        /// <summary>
        /// image复制为rendertexture
        /// </summary>
        /// <param name="image"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public static Texture CopyToRenderTexture(Texture image, string name = null) {
            RenderTexture rtx = new RenderTexture(image.width, image.height, 0, RenderTextureFormat.ARGB32,
                image.mipmapCount);
            rtx.name = name ?? image.name;
            rtx.wrapMode = image.wrapMode;
            rtx.filterMode = image.filterMode;
            rtx.mipMapBias = image.mipMapBias;
            rtx.useMipMap = image.mipmapCount > 1;
            rtx.antiAliasing = 1;
            rtx.wrapMode = TextureWrapMode.Clamp;

            _renderCopyMtr = _renderCopyMtr ?? new Material(SpriteCharaLoader.ShaderCopyTexture);

            Graphics.SetRenderTarget(rtx);
            GL.LoadOrtho();
            _renderCopyMtr.mainTexture = image;
            _renderCopyMtr.SetPass(0);
            GL.Color(new Color(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
            GL.Begin(GL.TRIANGLES);
            GL.TexCoord(new Vector3(0f, 0f, 0f));
            GL.Vertex3(0f, 0f, 0f);
            GL.TexCoord(new Vector3(0f, 1f, 0f));
            GL.Vertex3(0f, 1f, 0f);
            GL.TexCoord(new Vector3(1f, 1f, 0f));
            GL.Vertex3(1f, 1f, 0f);
            GL.TexCoord(new Vector3(0f, 0f, 0f));
            GL.Vertex3(0f, 0f, 0f);
            GL.TexCoord(new Vector3(1f, 1f, 0f));
            GL.Vertex3(1f, 1f, 0f);
            GL.TexCoord(new Vector3(1f, 0f, 0f));
            GL.Vertex3(1f, 0f, 0f);
            GL.End();

            _renderCopyMtr.mainTexture = null;
            Graphics.SetRenderTarget(null);
            return rtx;
        }
    }
}