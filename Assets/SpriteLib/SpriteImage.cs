using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SpriteLib {
    /// <summary>
    /// sprite的image
    /// </summary>
    public class SpriteImage {
        public SpriteCharacter schara;
        public string name; // image的name标识

        private readonly List<SpriteLayer> _AlayerLink; // 链接的layer
        public SpriteImgAtlas satlas;
        public SpriteImgAtlas satlasP;
        public SpriteVectorData vec_data;
        public Rect rectuv = new Rect(0f, 0f, 1f, 1f); // uv的rect
        public Rect rectuvP;
        
        public int width; // 图片的像素宽度
        public int height; // 图片的像素高度

        private Texture _texture; // 独立图片类型，可能不需要分开
        private Texture _textureP;
        // public Sprite sprite; // 使用的sprite

        public static TextureFormat renderingTextureFormat = TextureFormat.ARGB32;

        #region ctor

        public SpriteImage(SpriteCharacter schara, string name) {
            this.schara = schara;
            _AlayerLink = new List<SpriteLayer>();
            this.name = name;
        }

        #endregion

        /// <summary>
        /// 获取import类型的srclayer
        /// </summary>
        /// <param name="slay"></param>
        /// <returns></returns>
        public SpriteLayer GetImportSource(SpriteLayer slay) {
            SpriteCharacter schr = slay.SCharacter;
            int count = _AlayerLink.Count;
            for (int i = 0; i < count; i++) {
                // 遍历image链接的layer
                SpriteLayer layer = _AlayerLink[i];
                if (!layer.IsRelevance() && layer != slay && layer.SCharacter == schr) {
                    return layer;
                }
            }

            return null;
        }
        
        /// <summary>
        /// 获取img所属的texture
        /// </summary>
        /// <returns></returns>
        public Texture GetImg() => _texture == null ? (satlas == null ? null : satlas.GetImage()) : _texture;

        /// <summary>
        /// 从atlas设置image
        /// </summary>
        /// <param name="satlas"></param>
        /// <param name="rc"></param>
        /// <returns></returns>
        public SpriteImage SetImg(SpriteImgAtlas satlas, RectInt rc) {
            float input_width = satlas.InputWidth;
            float input_height = satlas.InputHeight;
            this.satlas = satlas;
            width = rc.width; // 设定宽高
            height = rc.height;
            // 初始化uv
            rectuv.Set((float)rc.x / input_width,
                (float)rc.y / input_height,
                (float)rc.width / input_width,
                (float)rc.height / input_height);
            return this;
        }

        /// <summary>
        /// 获取image的input 宽高，即atlas纹理的input宽高
        /// </summary>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <returns></returns>
        public bool GetInputWH(ref int width, ref int height) {
            if (satlas != null) {
                width = satlas.InputWidth;
                height = satlas.InputHeight;
            }
            else {
                Texture img = GetImg(); // 获取img
                if (img == null) {
                    return false;
                }

                width = img.width;
                height = img.height;
            }

            return true;
        }

        /*#region sprite方式

        /// <summary>
        /// 设置sprite
        /// </summary>
        /// <param name="sp"></param>
        /// <param name="title"></param>
        public void SetSprite(Sprite sp, string title) {
            sprite = sp;
            name = title;
            _sprite_texture = sprite.texture;
            int w = _sprite_texture.width;
            int h = _sprite_texture.height;
            rectuv = sprite.rect;
            rectuv.x /= w;
            rectuv.y /= h;
            rectuv.width /= w;
            rectuv.height /= h;
            width = (int)sprite.textureRect.width;
            height = (int)sprite.textureRect.height;
        }

        #endregion*/

        #region vector相关

        /// <summary>
        /// 设定image的vecdata
        /// </summary>
        /// <param name="vec"></param>
        /// <returns></returns>
        public SpriteImage SetVectorData(SpriteVectorData vec) {
            if (vec_data != null) {
                if (vec_data == vec) {
                    return this;
                }

                vec_data = null;
            }

            vec_data = vec;
            if (vec_data != null && vec_data.IsLusterLayerMask()) {
                
            }

            return this;
        }

        #endregion

        #region link管理

        /// <summary>
        /// 绑定layer
        /// </summary>
        /// <param name="layer"></param>
        /// <returns></returns>
        public SpriteImage Assign(SpriteLayer layer) {
            _AlayerLink.Add(layer);
            return this;
        }

        /// <summary>
        /// 解绑layer
        /// </summary>
        /// <param name="layer"></param>
        /// <returns></returns>
        public SpriteImage Deassign(SpriteLayer layer) {
            _AlayerLink.Remove(layer);
            return this;
        }

        #endregion

        /// <summary>
        /// ondestroy方法
        /// </summary>
        public void Destruct() {
            vec_data = null;
            _texture = null;
        }

        /// <summary>
        /// 创建layer的简单网格
        /// </summary>
        /// <param name="lay"></param>
        /// <returns></returns>
        public Mesh CreateSimpleMesh(SpriteLayer lay) {
            Mesh mesh = new Mesh();
            Vector2[] Auv;
            Vector3[] Aver;
            int[] Atri;
            CreateSimpleMesh(lay, out Auv, out Aver, out Atri, out int _, out int _);
            mesh.vertices = Aver;
            mesh.triangles = Atri;
            mesh.uv = Auv;
            return mesh;
        }

        /// <summary>
        /// 创建layer的简单网格
        /// </summary>
        /// <param name="lay"></param>
        /// <param name="Auv"></param>
        /// <param name="Aver"></param>
        /// <param name="Atri"></param>
        /// <param name="cver"></param>
        /// <param name="ctri"></param>
        public void CreateSimpleMesh(SpriteLayer lay, out Vector2[] Auv, out Vector3[] Aver, out int[] Atri,
            out int cver, out int ctri) {
            float ppu = lay.SCharacter.ppu;
            float x = width * 0.5f / ppu;
            float y = height * 0.5f / ppu;
            Aver = new Vector3[4] {
                new Vector3(-x, -y, 0f),
                new Vector3(-x, y, 0f),
                new Vector3(x, y, 0f),
                new Vector3(x, -y, 0f)
            };
            Auv = new Vector2[4] {
                new Vector2(rectuv.x, rectuv.y),
                new Vector2(rectuv.x, rectuv.yMax),
                new Vector2(rectuv.xMax, rectuv.yMax),
                new Vector2(rectuv.xMax, rectuv.y)
            };
            Atri = new int[6] { 0, 1, 2, 0, 2, 3 };
            cver = 4;
            ctri = 6;
        }
    }
}