using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/*
录屏路径：`Assets/Q2/CandyCrush.MP4`

请仔细观察根目录中提供的知名消除游戏 Candy Crush 录屏中，选关界面对话框 Play 按钮的动画效果，请复刻这一效果，使用代码实现或者 Animation 均可，动画包括：
1. 按钮出现
2. 按钮按下
3. 按钮弹起
*/

public class Q2 : MonoBehaviour
{
    [SerializeField]
    private Button button = null; 

    private Animator animator = null;
    
    private const string show = "Show";
    private const string down = "Down";
    private const string up = "Up";

    private Animator ButtonAnimator
    {
        get
        {
            if (animator == null)
                button.TryGetComponent<Animator>(out animator);
            if(animator == null)
                Debug.LogError("animator is null");
            return animator;
        }
    }
    public void OnShowBtnClick()
    {
        // TODO: 请在此处开始作答
        ButtonAnimator?.Play(show, -1,0);
    }

    public void OnTouchDownBtnClick()
    {
        // TODO: 请在此处开始作答
        ButtonAnimator?.Play(down, -1,0);
    }

    public void OnTouchUpBtnClick()
    {
        // TODO: 请在此处开始作答
        ButtonAnimator?.Play(up, -1,0);
    }
}
