using System.Collections.Generic;

namespace SpriteLib {
    /// <summary>
    /// sprite的组合group
    /// </summary>
    public class SpriteGroupContainer {
        private SpriteLayer _slayer; // 主layer
        public SpriteGroupContainer container;

        public int preserve_contain_layers;
        private List<SpriteLayer> _Achild;

        private int _inner_level;
        public SpriteGroupContainer groupParent; // 父级容器

        #region 属性方法

        /// <summary>
        /// group内layer的索引器
        /// </summary>
        /// <param name="i"></param>
        public SpriteLayer this[int i] => i >= _Achild.Count ? null : _Achild[i];

        #endregion

        #region ctor

        public SpriteGroupContainer(SpriteLayer lay, SpriteGroupContainer con = null) {
            _slayer = lay;
            _Achild = new List<SpriteLayer>(2);
            container = con;
        }

        #endregion
        
        /// <summary>
        /// 获取有效的主layer
        /// </summary>
        /// <returns></returns>
        public SpriteLayer GetBaseLayer() => _slayer;

        /// <summary>
        /// 在当前组的layer数
        /// </summary>
        /// <returns></returns>
        public int CountLayers() => preserve_contain_layers < 0 ? _Achild.Count : preserve_contain_layers;


        /// <summary>
        /// 更新内部的layer链接
        /// </summary>
        /// <returns></returns>
        public SpriteGroupContainer UpdateLinks() {
            SpriteFrame sf = _slayer.sframe;
            if (preserve_contain_layers >= 0) {
                
            }
            else {
                _inner_level = 0;
            }
            return this;
        }

        /// <summary>
        /// 清空当前这个container内的所有laiyer
        /// </summary>
        /// <param name="set_to_parent_group"></param>
        public void ClearAllLayers(bool set_to_parent_group = false) {
            int count = _Achild.Count;
            for (int i = 0; i < count; i++) {
                SpriteLayer layer = _Achild[i];
                if (layer.GroupParent == this) {
                    layer.GroupParent = null;
                    if (set_to_parent_group && _slayer.GroupParent != null) {
                        _slayer.GroupParent.AddL(layer);
                    }
                }
            }
            _Achild.Clear();
        }

        /// <summary>
        /// 添加一个layer到当前container
        /// </summary>
        /// <param name="lay"></param>
        /// <param name="change_variables"></param>
        public void AddL(SpriteLayer lay, bool change_variables = false) {


            Helper.PushIdentical(_Achild, lay);
            lay.GroupParent = this;
        }

        public void SpliceL(SpriteLayer layer) {
            _Achild.Remove(layer);
            if (layer.GroupParent != this) {
                return;
            }

            layer.GroupParent = null;
        }

        public int SetInnerLevel(int lvl) {
            if (preserve_contain_layers >= 0) {
                return CountLayerWhole();
            }
            _inner_level = lvl;
            int num = 0;
            int count = _Achild.Count;
            for (int i = 0; i < count; i++) {
                SpriteLayer layer = _Achild[i];
                ++num;
                if (layer.IsGroup()) {
                    num += layer.group.SetInnerLevel(lvl + 1);
                }
            }
            return num;
        }

        public int CountLayerWhole() {
            int clayer = CountLayers(); // 内部layer数量
            int count = 0;
            for (int i = 0; i < clayer; i++) {
                ++count;
                SpriteLayer slayer = _Achild[i];
                if (slayer.IsGroup()) {
                    count += slayer.group.CountLayerWhole();
                }
            }

            return count;
        }
    }
}