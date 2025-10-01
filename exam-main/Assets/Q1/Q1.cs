using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/**
界面上有三个输入框，分别对应 X,Y,Z 的值，请实现 {@link Q1.onGenerateBtnClick} 函数，生成一个 10 × 10 的可控随机矩阵，并显示到界面上，矩阵要求如下：
1. {@link COLORS} 中预定义了 5 种颜色
2. 每个点可选 5 种颜色中的 1 种
3. 按照从左到右，从上到下的顺序，依次为每个点生成颜色，(0, 0)为左上⻆点，(9, 9)为右下⻆点，(0, 9)为右上⻆点
4. 点(0, 0)随机在 5 种颜色中选取
5. 其他各点的颜色计算规则如下，设目标点坐标为(m, n）：
    a. (m, n - 1)所属颜色的概率为基准概率加 X%
    b. (m - 1, n)所属颜色的概率为基准概率加 Y%
    c. 如果(m, n - 1)和(m - 1, n)同色，则该颜色的概率为基准概率加 Z%
    d. 其他颜色平分剩下的概率
*/
public class Q1 : MonoBehaviour
{
    private static readonly Color[] COLORS = new Color[]
    {
        Color.red,
        Color.green,
        Color.blue,
        Color.yellow,
        new Color(1f, 0.5f, 0f) // Orange
    };

    // 每个格子的大小
    private const float GRID_ITEM_SIZE = 75f;

    [SerializeField] private InputField xInputField = null;

    [SerializeField] private InputField yInputField = null;

    [SerializeField] private InputField zInputField = null;

    [SerializeField] private Transform gridRootNode = null;

    [SerializeField] private GameObject gridItemPrefab = null;

    private const int COL_NUM = 10;
    private const int ROW_NUM = 10;
    private const int AllCount = ROW_NUM * COL_NUM;
    private static float BaseProbability => 1f / COLORS.Length;

    private float x, y, z;
    private bool isItemInit;
    private Image[] ItemArray;
    private int[] ItemColorIndexArray;
    private readonly float[] colorProbabilityArray = new float[COLORS.Length];

    public void OnGenerateBtnClick()
    {
        // TODO: 请在此处开始作答

        //初始化格子，根据初始化标志位只初始化一次
        InitItem();
        //获取输入框中的输入转化成概率输入值(包含基础概率)
        GetInputProbability();
        //更新所有格子的颜色
        UpdateItemColor();
    }

    private void InitItem()
    {
        if (isItemInit)
            return;

        //初始化格子并缓存
        ItemArray = new Image[AllCount];
        ItemColorIndexArray = new int[AllCount];
        for (int i = 0; i < AllCount; i++)
        {
            var o = Instantiate(gridItemPrefab, gridRootNode);
            o.name = $"gridItem_{i}";
            ItemArray[i] = o.GetComponent<Image>();
        }

        isItemInit = true;
    }

    private void GetInputProbability()
    {
        x = y = z = 0f;
        float.TryParse(xInputField.text, out x);
        float.TryParse(yInputField.text, out y);
        float.TryParse(zInputField.text, out z);

        //将输入的数字转化成概率，加上基础概率，钳到0-1
        x = Mathf.Clamp01(x / 100f + BaseProbability);
        y = Mathf.Clamp01(y / 100f + BaseProbability);
        z = Mathf.Clamp01(z / 100f + BaseProbability);
    }

    private void UpdateItemColor()
    {
        for (int r = 0; r < ROW_NUM; r++)
        {
            for (int c = 0; c < COL_NUM; c++)
            {
                //遍历计算当前格子各个颜色的概率值
                ResetProbability(r, c);

                //根据概率值随机选取一个颜色索引，缓存索引，并通过索引更新颜色
                var index = r * ROW_NUM + c;
                var colorIndex = ItemColorIndexArray[index] = GetColorIndexByProbability();
                ItemArray[index].color = COLORS[colorIndex];
            }
        }
    }

    /// <summary>
    /// 计算指定坐标格子各个颜色所对应的概率
    /// </summary>
    /// <param name="r"></param>
    /// <param name="c"></param>
    private void ResetProbability(int r, int c)
    {
        //获取上面/左面格子的颜色索引
        var index_x = c > 0 ? r * ROW_NUM + c - 1 : -1;
        var colorIndex_x = index_x >= 0 ? ItemColorIndexArray[index_x] : -1;
        var index_y = r > 0 ? (r - 1) * ROW_NUM + c : -1;
        var colorIndex_y = index_y >= 0 ? ItemColorIndexArray[index_y] : -1;

        //上左均为有效，且同色，则应用一色概率为基础+Z，其余均分
        if (colorIndex_x == colorIndex_y && colorIndex_x >= 0)
        {
            var curColorProbability = z;
            var otherColorProbability = (1f - curColorProbability) / (COLORS.Length - 1);
            for (var i = 0; i < colorProbabilityArray.Length; i++)
            {
                colorProbabilityArray[i] = otherColorProbability;
                if (i == colorIndex_x)
                    colorProbabilityArray[i] = curColorProbability;
            }

            return;
        }

        var useNum = 0;
        var probability_x = 0f;
        var probability_y = 0f;

        //如果左面格子有效，记录基础+x概率
        if (colorIndex_x >= 0)
        {
            useNum++;
            probability_x = x;
        }

        //如果上面格子有效，且左面颜色占用的概率还有余量(< 1)
        if (colorIndex_y >= 0 && probability_x < 1f)
        {
            useNum++;
            probability_y = Mathf.Min(y, 1 - probability_x); //记录基础+y概率和余量中的最小值
        }

        //均分剩余概率
        var lastColorProbability = (1f - probability_x - probability_y) / (COLORS.Length - useNum);

        for (var i = 0; i < colorProbabilityArray.Length; i++)
        {
            colorProbabilityArray[i] = lastColorProbability;
            if (i == colorIndex_x && probability_x > 0)
                colorProbabilityArray[i] = probability_x;
            if (i == colorIndex_y && probability_y > 0)
                colorProbabilityArray[i] = probability_y;
        }
    }

    /// <summary>
    /// 随机确定一个颜色，返回颜色索引
    /// </summary>
    /// <returns></returns>
    private int GetColorIndexByProbability()
    {
        var probability = Random.Range(0, 1f);
        var probabilityStep = 0f;
        for (int i = 0; i < 5; i++)
        {
            probabilityStep += colorProbabilityArray[i];
            if (probability < probabilityStep)
                return i;
        }

        return 0;
    }
}