using SpriteLib.JsonData;
using UnityEngine;

namespace SpriteLib {
    /// <summary>
    /// 单个frame的layer层
    /// </summary>
    public class SpriteLayer {
        public SpriteFrame sframe; // 父级frame
        private SpriteImage _image; // 目标image

        public string name; // layer的名称
        internal META varitem;
        public float alpha = 1f; // 当前这个layer的alpha值
        public float x = 0f; // sprite绘制位置中心的x偏移
        public float y = 0f; // sprite绘制位置中心的y偏移
        public float cell_width; // sprite的宽度
        public float cell_height; // sprite的高度
        public float scl_x = 1f; // 尺度x
        public float scl_y = 1f; // 尺度y
        public float rotR = 0f; // 旋转rad

        private int _type; // type bits

        public Sprite createdSprite;
        public SpriteGroupContainer group; // 所属的组
        
        #region 属性方法

        /// <summary>
        /// 绑定的image
        /// </summary>
        public SpriteImage Image {
            get => _image;
            set {
                if (_image != null) {
                    _image.Deassign(this);
                }

                _image = value;
                if (_image == null) {
                    return;
                }

                _image.Assign(this);
            }
        }

        /// <summary>
        /// 纹理
        /// </summary>
        public Texture UseTexture => _image.GetImg();
        
        /// <summary>
        /// 父级character
        /// </summary>
        public SpriteCharacter SCharacter => sframe.SCharacter;

        /// <summary>
        /// 在pose的canvas上的left位置
        /// </summary>
        public int CanvasLeft => Helper.IntF(x) - Image.width / 2 + sframe.SPose.width / 2;

        /// <summary>
        /// 在pose的canvas上的top位置
        /// </summary>
        public int CanvasTop => Helper.IntF(y) - Image.height / 2 + sframe.SPose.height / 2;

        /// <summary>
        /// 图形的left位置
        /// </summary>
        public int ImgLeft => Helper.IntF(x) - Image.width / 2;

        /// <summary>
        /// 图形的top位置
        /// </summary>
        public int ImgTop => Helper.IntF(y) - Image.height / 2;

        /// <summary>
        /// 旋转中心
        /// </summary>
        public float RotCenterX => IsTransformed() ? x : RotCenterTransformedX;

        /// <summary>
        /// 旋转中心
        /// </summary>
        public float RotCenterY => IsTransformed() ? y : RotCenterTransformedY;

        public float RotCenterTransformedX => Helper.IntF(x) - Image.width / 2 + Image.width * 0.5f;

        public float RotCenterTransformedY => Helper.IntF(y) - Image.height / 2 + Image.height * 0.5f;

        public SpriteGroupContainer GroupParent {
            get => !IsGroup() ? group : group.groupParent;
            set {
                if (IsGroup())
                    group.groupParent = value;
                else
                    group = value;
            }
        }

        
        #endregion

        #region ctor

        public SpriteLayer(SpriteFrame sframe) => this.sframe = sframe;

        #endregion

        /*#region sprite方式

        /// <summary>
        /// 加载sprite
        /// </summary>
        /// <param name="sprite"></param>
        public void LoadSprite(Sprite sprite) {
            // 处理flip、scale和rotate
            name = sprite.name;
            _image = new SpriteImage(sframe.SCharacter);
            _image.SetSprite(sprite, name);
            _image.Assign(this);
            sframe.SCharacter.AssignImage(_image);
        }

        #endregion*/

        #region 加载

        /// <summary>
        /// 转换comment
        /// </summary>
        private void ParseComment() {
            name = varitem.Get("layer_name"); // 设定名称
            scl_x = varitem.Get("zoom_x", 1f);
            scl_y = varitem.Get("zoom_y", 1f);
            rotR = varitem.Get("rotR", 0f);
            varitem = null;
        }

        /// <summary>
        /// 读取aseprite的文件的cell
        /// </summary>
        /// <param name="frame_data"></param>
        /// <param name="layer_data"></param>
        /// <param name="pose_data"></param>
        /// <param name="aim_data"></param>
        internal void LoadImageA(AseJsonCharacter._PoseData pose_data, AseJsonCharacter._AimData aim_data,
            AseJsonCharacter._FrameData frame_data, AseJsonCharacter._LayerData layer_data) {
            AseJsonCharacter._GroupData group_layer_data = layer_data.groupdata;
            varitem = layer_data.meta;
            ParseComment();

            alpha = group_layer_data.alpha * alpha;
            name = string.IsNullOrEmpty(name) ? layer_data.layername : name;
            // alpha = layer_data.alpha;
            // name = layer_data.name; // 设定名称
            RectInt rc = layer_data.posrc; // 设定cell位置的rect
            // 根据canvas计算中心位置
            x = (rc.x + rc.width / 2f) - sframe.sseq.width / 2f;
            y = (rc.y + rc.height / 2f) - sframe.sseq.height / 2f;
            cell_width = rc.width;
            cell_height = rc.height;
            Image = SCharacter.GetImgByName(name);
        }

        #endregion
        
        /// <summary>
        /// flip copy
        /// </summary>
        /// <param name="frame"></param>
        /// <param name="flip_x"></param>
        /// <param name="flip_y"></param>
        /// <returns></returns>
        public SpriteLayer CopyFlip(SpriteFrame frame, bool flip_x = true, bool flip_y = false) {
            SpriteLayer layer = new SpriteLayer(frame) {
                Image = Image,
                name = name,
                alpha = alpha,
                x = flip_x ? -x : x,
                y = flip_y ? -y : y,
                scl_x = flip_x ? -scl_x : scl_x,
                scl_y = flip_y ? -scl_y : scl_y,
                rotR = rotR
            };
            if ((flip_x ? -1 : 1) * (flip_y ? -1 : 1) < 0) {
                layer.rotR = -layer.rotR;
            }

            return layer;
        }

        /// <summary>
        /// 获取当前这个layer的变换矩阵
        /// </summary>
        /// <returns></returns>
        public Matrix4x4 GetTransformMatrix() =>
            Matrix4x4.Translate(new Vector3(x / SCharacter.ppu, -y / SCharacter.ppu, 0f)) *
            Matrix4x4.Rotate(Quaternion.Euler(0f, 0f, -rotR / Helper.PI * 180f)) *
            Matrix4x4.Scale(new Vector3(scl_x, scl_y, 1f));

        /// <summary>
        /// 是否x方向flip
        /// </summary>
        /// <returns></returns>
        public bool IsXFlipped() => sframe != null && sframe.IsXFlipped();
        /// <summary>
        /// 是否y方向flip
        /// </summary>
        /// <returns></returns>
        public bool IsYFlipped() => sframe != null && sframe.IsYFlipped();

        public bool IsImport() => (_type & 1) > 0;
        
        public bool IsVector() => (_type & 2) > 0;

        public bool IsFloat() => (_type & 4) > 0;

        public bool IsGroup() => (_type & 8) > 0;

        public bool IsDrawable() => !IsImport() && !IsVector() && !IsGroup();

        public bool IsRelevance() => IsImport() || IsGroup();

        public bool IsTransformed() => rotR != 0.0 || scl_x != 1.0 || scl_y != 1.0;

        public SpriteLayer GetImportSource() => !IsImport() ? this : _image.GetImportSource(this);
        
        public override string ToString() => "<" + nameof(SpriteLayer) + ">" + name + "..." + sframe;
    }
}