using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace SpriteLib {
    /// <summary>
    /// animator基类
    /// </summary>
    public class BasicAnimator : MonoBehaviour {
        public string first_anim_name;
        protected int _width;
        protected int _height;
        protected int _frame_count; // 当前动画序列帧的帧数
        protected int _loop_to; // 动画循环to
        protected int _loop_count; // loop次数
        private float _loop_to_shiftT; // 在loop_to状态时动画需要的偏移时间
        protected bool _stopped_init = true; // 动画开始前的前一帧标志，需要进行初始化
        private float _anim_accT; // 动画运行的累计时间，实时

        private int _iframe_changed_count; // 在一次update中帧index改变的量
        protected int _iframe; // 当帧的index
        protected bool _is_looping_to; // 是否正在loop to状态


        public bool multiply_global_timescale = true; // 是否乘以全局timescale
        public bool auto_update = true; // 是否使用unity的update方法来更新动画

        protected string[] _Aframe_snd;
        protected Action[] _Aframe_action; // 帧的action

        #region 属性方法

        /// <summary>
        /// 参考fps
        /// </summary>
        public int ReferFps => Application.targetFrameRate;
        
        #endregion

        #region unity event

        protected virtual void Awake() {
            if (_Aframe_action != null) {
                return;
            }

            _Aframe_snd = new string[_frame_count];
            _Aframe_action = new Action[_frame_count];
        }

        protected virtual void Update() {
            if (!auto_update) { // 不允许自动更新animator时返回
                return;
            }

            float df = Time.deltaTime * ReferFps;
            UpdateAnimator(df);
        }

        #endregion

        /// <summary>
        /// 动画帧是否改变
        /// </summary>
        /// <returns></returns>
        public bool IsChanged() => _iframe_changed_count > 0;

        /// <summary>
        /// 处于loop状态
        /// </summary>
        /// <returns></returns>
        public bool IsLooping() => _loop_count > 0;

        /// <summary>
        /// 是否在loopingto状态
        /// </summary>
        /// <returns></returns>
        public bool IsLoopingToPreFrame() => _is_looping_to;

        /// <summary>
        /// animator更新
        /// </summary>
        /// <param name="df"></param>
        /// <returns></returns>
        public virtual bool UpdateAnimator(float df = 1f) {
            bool frame_changed = false; // frame改变
            bool frame_changed_to_next = false; // frame改变到下一个帧
            _iframe_changed_count = 0; // 改变数设为0
            if (_frame_count == 0) {
                // 当总帧数为0时
                return false;
            }

            /*if (multiply_global_timescale) { // 需要基于全局的timescale时
                df *= Time.timeScale;
            }*/

            if (_stopped_init) {
                // 当动画停止状态时, 需要进行初始化
                _stopped_init = false; // 解除停止，进入运行
                _iframe_changed_count++;
                frame_changed_to_next = true;
                frame_changed = true;
            }
            else if (df > 0f) {
                _anim_accT += df; // 动画时间累积
                _is_looping_to = false;
                while (_anim_accT >= GetFrameEndT(_iframe)) { // 累计时间超过当前帧的结束时间时
                    ++_iframe_changed_count; // 帧改变数增加
                    if (_iframe >= _frame_count - 1) { // 完成了一个帧序列时
                        int pre_iframe = _iframe;
                        ++_loop_count; // 循环累计++
                        _anim_accT -= _loop_to_shiftT != 0f ? _loop_to_shiftT : GetFrameEndT(_iframe); // 偏移到loop to位置
                        _iframe = _loop_to; // loop到指定帧
                        _is_looping_to = true; // 设定looping to
                        if (_iframe != pre_iframe) {
                            // loop to的帧数和末尾帧数不一样时
                            frame_changed = true;
                        }
                    }
                    else { // 正常序列内循环
                        _iframe++; // 帧index增加
                        frame_changed_to_next = frame_changed = true;
                    }
                }
            }

            if (frame_changed_to_next) {
                if (_Aframe_action != null) {
                    // 触发framechanged方法
                    Action action = _Aframe_action[_iframe];
                }

                if (_Aframe_snd != null) {
                    // 触发frame snd
                    string snd = _Aframe_snd[_iframe];
                }
            }


            return frame_changed;
        }

        /// <summary>
        /// 设置loop to的frame
        /// </summary>
        /// <param name="index"></param>
        public void SetLoopToFrame(int index) {
            CalculateFrameDuration();
            _loop_to = Helper.Min(_frame_count - 1, index); // 设定loop to的起始帧
            UpdateLoopToShiftT();
        }

        /// <summary>
        /// 计算每个帧的时间
        /// </summary>
        public void CalculateFrameDuration() {
            float t = 0; // 累积时间轴
            _loop_to = Helper.Min(_frame_count - 1, _loop_to);

            for (int i = 0; i < _frame_count; i++) { // 遍历内部的各个frame
                t += GetFrameDuration(i); // 时间累积
                SetFrameEndT(i, t); // 设定每个帧对应的结束时间
            }

            UpdateLoopToShiftT(); // 更新loopto的偏移时间
        }

        /// <summary>
        /// 更新loopto的偏移时间，为整个序列的结束时间 - loop to帧的上一帧的那个帧的结束时间
        /// </summary>
        /// <param name="set_val">设定值，-1为计算</param>
        public void UpdateLoopToShiftT(float set_val = -1f) {
            _loop_to_shiftT = set_val < 0f ? GetFrameEndT(_frame_count - 1) - GetFrameEndT(_loop_to - 1) : set_val;
        }


        #region 属性获取
        
        /// <summary>
        /// 获取循环的次数
        /// </summary>
        /// <returns></returns>
        public int GetLoopCount() => _loop_count;

        /// <summary>
        /// 获取当前frame的index
        /// </summary>
        /// <returns></returns>
        public int GetCurrentFrame() => _iframe;

        /// <summary>
        /// 获取循环的frame的起始index
        /// </summary>
        /// <returns></returns>
        public int GetLoopBackFrame() => _loop_to;

        #endregion

        /// <summary>
        /// 获取指定index的frame的持续时间
        /// </summary>
        /// <param name="i"></param>
        /// <returns></returns>
        protected virtual float GetFrameDuration(int i) => 1;

        /// <summary>
        /// 获取某个帧的结束时间
        /// </summary>
        /// <param name="i">指定的帧index</param>
        /// <returns></returns>
        protected virtual float GetFrameEndT(int i) => i < 0 ? 0 : 1;

        /// <summary>
        /// 设置某个帧的duration
        /// </summary>
        /// <param name="i">指定帧的index</param>
        /// <param name="t">要设定的time</param>
        protected virtual void SetFrameDuration(int i, float t) {
        }

        /// <summary>
        /// 设置某个帧的结束时间
        /// </summary>
        /// <param name="i"></param>
        /// <param name="t"></param>
        protected virtual void SetFrameEndT(int i, float t) {
        }

        /// <summary>
        /// 动画的frame数量
        /// </summary>
        /// <returns></returns>
        public int CountTotalFrame() => _frame_count;

        /// <summary>
        /// 获取整个动画序列的duration
        /// </summary>
        /// <returns></returns>
        public float GetDuration() => GetFrameEndT(_frame_count - 1);

        /// <summary>
        /// 扩展整个动画序列的时间到newDuration
        /// </summary>
        /// <param name="newDuration"></param>
        public void ExtendDuration(float newDuration) {
            float ratio = newDuration / GetFrameEndT(_frame_count - 1); // 计算extend的比率
            for (int i = 0; i < _frame_count; i++) { // 遍历每个帧设置duration和end时间
                SetFrameDuration(i, GetFrameDuration(i) * ratio);
                SetFrameEndT(i, GetFrameEndT(i) * ratio);
            }

            _anim_accT = _anim_accT * ratio; // 当前时间进行缩放
            _loop_to_shiftT = _loop_to_shiftT * ratio;
        }

        /// <summary>
        /// 重设animator的动画
        /// </summary>
        /// <param name="set_frame_i">重设时初始的frame index</param>
        /// <param name="use_ref60"></param>
        public void AnimReset(int set_frame_i = 0, bool use_ref60 = false) {
            _loop_count = 0; // loop数清空
            if (!use_ref60) {
                // 限定设置的帧index的范围
                _iframe = Helper.Clamp(set_frame_i, 0, _frame_count - 1);
                // 时间设置为当前帧的开始时间，即上一帧的结束时间
                _anim_accT = _iframe <= 0 ? 0f : GetFrameEndT(_iframe - 1);
            }
            else {
                float duration = GetDuration();
                if (set_frame_i >= duration) {
                    
                }
            }

            _stopped_init = true;
            _iframe_changed_count = 0;
            _is_looping_to = false;
        }

        #region 复制

        /// <summary>
        /// 复制变量到另一个animator
        /// </summary>
        /// <param name="dst_animator"></param>
        /// <param name="copy_anim_data"></param>
        public void CopyValuesTo(BasicAnimator dst_animator, bool copy_anim_data = false) {
            dst_animator._frame_count = _frame_count;
            dst_animator._loop_to = _loop_to;
            dst_animator.auto_update = auto_update;
            if (!copy_anim_data) {
                return;
            }

            CalculateFrameDuration();
            dst_animator.AnimSetFrom(this);
        }

        /// <summary>
        /// 从另一个animator设置动画参数
        /// </summary>
        /// <param name="animator"></param>
        public void AnimSetFrom(BasicAnimator animator) {
            _loop_count = 0;
            _anim_accT = animator._anim_accT;
            _stopped_init = animator._stopped_init;
            _iframe = 0;
            int stopped = _stopped_init ? 1 : 0;
            UpdateAnimator(0f);
            if (stopped != 0) {
                UpdateAnimator(0f);
            }

            _iframe_changed_count = 0;
            _is_looping_to = false;
        }

        #endregion

        /// <summary>
        /// ondestroy
        /// </summary>
        public virtual void Destruct() {
            _Aframe_action = null;
            _Aframe_snd = null;
        }
    }
}