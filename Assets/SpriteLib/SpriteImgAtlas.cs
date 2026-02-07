using System;
using System.Collections.Generic;
using AtlasPacker;
using SpriteLib.JsonData;
using UnityEngine;

namespace SpriteLib {
    /// <summary>
    /// sprite的image的atlas
    /// </summary>
    public class SpriteImgAtlas : IDisposable {
        public SpriteCharacter schara; // 所属的character

        public static int atlas_count; // atlas的数量
        private SpriteTexture _simage; // 使用的texture
        // public int image_index = -1; // image的index索引
        private SpriteImgAtlasUv[] _Auv; // uv表
        // internal int margin; // atlas内部排布的margin

        #region 属性方法

        public int SourceWidth => _simage.Width; // 原始宽度
        
        /// <summary>
        /// 实际纹理高度
        /// </summary>
        public int SourceHeight => _simage.Height;
        
        /// <summary>
        /// 纹理定义宽度
        /// </summary>
        public int InputWidth => _simage.InputWidth;
        
        public int InputHeight => _simage.InputHeight;

        #endregion

        #region 加载

        /// <summary>
        /// atlas读取
        /// </summary>
        /// <param name="json_chara"></param>
        /// <param name="Auv"></param>
        /// <param name="schara"></param>
        internal void LoadAtlas(AseJsonCharacter json_chara, List<IAtlasRect> Auv, SpriteCharacter schara) {
            Dispose();
            this.schara = schara;
            _Auv = new SpriteImgAtlasUv[Auv.Count];
            for (int i = 0; i < Auv.Count; i++) {
                IAtlasRect data = Auv[i];
                SpriteImgAtlasUv uv = _Auv[i] = new SpriteImgAtlasUv(data.id);
                RectInt packedUvRect = data.ToRect(); // 像素的rect
                uv.Set(packedUvRect); // 设定packed的像素区域
            }

            _simage = schara.LoadExternalPng(this, json_chara.tx.width, json_chara.tx.height);
            json_chara.tx.name = "<Texture>:" + this.schara.title + "@" + atlas_count;

            AssignImage();
        }

        /// <summary>
        /// 根据颜色数据和uv数据创建atlas
        /// </summary>
        /// <param name="json_chara"></param>
        /// <param name="Auv"></param>
        /// <param name="schara"></param>
        internal static void LoadAtlasStack(AseJsonCharacter json_chara,
            List<IAtlasRect> Auv, SpriteCharacter schara) {
            SpriteImgAtlas satlas = new SpriteImgAtlas();
            satlas.LoadAtlas(json_chara, Auv, schara);
            atlas_count++;
        }
        
        #endregion

        /// <summary>
        /// 加载内部的imageimage
        /// </summary>
        private void AssignImage() {
            if (_Auv.Length == 0 || schara == null || _simage == null) {
                return;
            }

            int len = _Auv.Length;
            RectInt rc = new RectInt();
            for (int i = 0; i < len; i++) { // 遍历uv配置
                SpriteImgAtlasUv uv = _Auv[i]; // 获取uv
                SpriteImage img = schara.GetImgByName(uv.id); // 获取image
                if (img == null) {
                    img = new SpriteImage(schara, uv.id); // 构建image并assign到character
                    schara.AssignImage(img);
                }

                // 基于像素的rect
                rc.x = uv.x; // + margin;
                rc.y = uv.y; // + margin;
                rc.width = uv.w; // - margin * 2;
                rc.height = uv.h; // - margin * 2;
                img.SetImg(this, rc); // 调用img设置uv
            }
        }
        
        /// <summary>
        /// 获取texture
        /// </summary>
        /// <returns></returns>
        public Texture GetImage() => _simage.image;

        /// <summary>
        /// 获取纹理的scale
        /// </summary>
        /// <returns></returns>
        public float GetDrawScale() => _simage.scale;

        public void Dispose() {
            if (_simage == null) {
                return;
            }

            _simage.Unload();
        }
    }
}