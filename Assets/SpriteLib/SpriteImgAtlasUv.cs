using UnityEngine;

namespace SpriteLib {
    /// <summary>
    /// image的uv
    /// </summary>
    public class SpriteImgAtlasUv {
        public string id;
        public int x; // 像素的rect
        public int y;
        public int w; // 像素rect的宽高
        public int h;
        public int extend_pixel;

        #region 属性方法

        public int Right => x + w;
        
        public int Top => y + h;
        
        public int Left => x;
        
        public int Bottom => y;

        #endregion

        #region ctor

        public SpriteImgAtlasUv(string id) {
            this.id = id;
        }

        #endregion

        /// <summary>
        /// 设定rect
        /// </summary>
        /// <param name="rc"></param>
        /// <returns></returns>
        public SpriteImgAtlasUv Set(RectInt rc) {
            x = rc.x;
            y = rc.y;
            w = rc.width;
            h = rc.height;
            return this;
        }

        /// <summary>
        /// 判断像素的点是否在内
        /// </summary>
        /// <param name="px"></param>
        /// <param name="py"></param>
        /// <returns></returns>
        public bool IsIn(int px, int py) {
            return Helper.BetweenCO(px, Left - extend_pixel, Right + extend_pixel) &&
                   Helper.BetweenCO(py, Bottom - extend_pixel, Top + extend_pixel);
        }

        /// <summary>
        /// 是否覆盖
        /// </summary>
        /// <param name="other"></param>
        /// <param name="extend"></param>
        /// <returns></returns>
        public bool IsCovering(SpriteImgAtlasUv other, float extend = 0f) {
            return Helper.IsCovering(Left, Right, other.Left, other.Right, extend) &&
                   Helper.IsCovering(Bottom, Top, other.Bottom, other.Top, extend);
        }

        /// <summary>
        /// 是否包含
        /// </summary>
        /// <param name="other"></param>
        /// <param name="extend"></param>
        /// <returns></returns>
        public bool IsContaining(SpriteImgAtlasUv other, float extend = 0f) {
            return Helper.IsContaining(Left, Right, other.Left, other.Right, extend) &&
                   Helper.IsContaining(Bottom, Top, other.Bottom, other.Top, extend);
        }
    }
}