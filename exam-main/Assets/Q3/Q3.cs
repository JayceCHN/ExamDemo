using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using Random = UnityEngine.Random;

/**
**该题目校招岗位可以不作答，社招需要作答。**

按照要求在 {@link Q3.onStartBtnClick} 中编写一段异步任务处理逻辑，具体执行步骤如下：
1. 调用 {@link Q3.loadConfig} 加载配置文件，获取资源列表
2. 根据资源列表调用 {@link Q3.loadFile} 加载资源文件
3. 资源列表中的所有文件加载完毕后，调用 {@link Q3.initSystem} 进行系统初始化
4. 系统初始化完成后，打印日志

附加要求
1. 加载文件时，需要做并发控制，最多并发 3 个文件
2. 加载文件时，需要添加超时控制，超时时间为 3 秒
3. 加载文件失败时，需要对单文件做 backoff retry 处理，重试次数为 3 次
4. 对错误进行捕获并打印输出
*/
public class Q3 : MonoBehaviour
{
    private const int MaxRetryCount = 3;
    private const int MaxParallelTaskCount = 3;
    private const int millisecondTimeout = 3000;
    private readonly StringBuilder failInfo = new StringBuilder();
    private readonly StringBuilder successInfo = new StringBuilder();
    private readonly SemaphoreSlim semaphore = new SemaphoreSlim(MaxParallelTaskCount);

    private int failCount = 0;
    private int successCount = 0;

    public async void OnStartBtnClick()
    {
        // TODO: 请在此处开始作答
        try
        {
            failCount = successCount = 0;
            failInfo.Clear();
            successInfo.Clear();
            var fileArray = await LoadConfig();
            Task[] taskTemp = new Task[fileArray.Length];

            for (int i = 0; i < fileArray.Length; i++)
            {
                await semaphore.WaitAsync();
                taskTemp[i] = LoadOneFile(fileArray[i]);
                //taskTemp[i] = LoadOneFileOtherFunc(fileArray[i]);
            }

            await Task.WhenAll(taskTemp);
            await InitSystem();

            successInfo.Insert(0, $"<color=green>加载成功信息 成功数量{successCount}=================</color>\n");
            Debug.Log(successInfo);
            failInfo.Insert(0, $"<color=red>加载失败信息 失败数量{failCount}=================</color>\n");
            Debug.Log(failInfo);
        }
        catch (Exception e)
        {
            Console.WriteLine("价值配置文件异常：" + e);
        }
    }

    private async Task LoadOneFile(string filename)
    {
        int timeOutTimes = 0;
        int exceptionTimes = 0;
        int lastTimes = MaxRetryCount;
        bool success = false;
        var cts = new CancellationTokenSource();
        while (lastTimes-- > 0)
        {
            var loadTask = LoadFile(filename); //当前给定加载函数无法传入取消Token,超时情况下任然会执行
            var delayTask = Task.Delay(millisecondTimeout, cts.Token);
            var anyTask = await Task.WhenAny(loadTask, delayTask);
            if (anyTask.Exception != null)
            {
                exceptionTimes++;
                continue;
            }

            if (anyTask != loadTask)
            {
                timeOutTimes++;
                continue;
            }

            //加载成功，记录尝试次数
            cts.Cancel();
            success = true;
            successCount++;
            successInfo.AppendLine($"{filename} 加载成功 剩余尝试次数：{lastTimes + 1}");
            break;
        }

        //不成功
        if (!success)
        {
            failCount++;
            failInfo.AppendLine($"{filename} 加载失败，异常失败次数 {exceptionTimes} 超时失败次数：{timeOutTimes}");
        }

        semaphore.Release();
    }

    #region 自定义增加了取消的加载接口

    private async Task LoadOneFileOtherFunc(string filename)
    {
        int timeOutTimes = 0;
        int exceptionTimes = 0;
        int lastTimes = MaxRetryCount;
        bool success = false;
        var delayCts = new CancellationTokenSource();
        var loadCts = new CancellationTokenSource();
        while (lastTimes-- > 0)
        {
            var loadTask = CustomLoadFile(filename, loadCts.Token);
            var delayTask = Task.Delay(millisecondTimeout, delayCts.Token);
            var anyTask = await Task.WhenAny(loadTask, delayTask);
            if (anyTask.Exception != null)
            {
                delayCts.Cancel();
                delayCts = new CancellationTokenSource();
                exceptionTimes++;
                continue;
            }

            if (anyTask != loadTask)
            {
                loadCts.Cancel();
                loadCts = new CancellationTokenSource();
                timeOutTimes++;
                continue;
            }

            //加载成功，记录尝试次数
            delayCts.Cancel();
            success = true;
            successCount++;
            successInfo.AppendLine($"{filename} 加载成功，剩余尝试次数：{lastTimes + 1}");
            break;
        }

        //不成功
        if (!success)
        {
            failCount++;
            failInfo.AppendLine($"{filename} 加载失败，异常失败次数 {exceptionTimes} 超时失败次数：{timeOutTimes}");
        }

        semaphore.Release();
    }

    /// <summary>
    /// 自定义带取消Token的加载文件
    /// </summary>
    /// <param name="file">文件名</param>
    /// <param name="token"></param>
    /// <returns></returns>
    public async Task CustomLoadFile(string file, CancellationToken token)
    {
        Debug.Log($"load file start: {file}");
        await Task.Delay(Random.Range(1000, 5000), token);
        if (Random.value > 0.05f)
        {
            Debug.Log($"load file success: {file}");
        }
        else
        {
            Debug.Log($"load file failed: {file}");
            throw new Exception($"Load file failed: {file}");
        }
    }

    #endregion

    // #region 以下是辅助测试题而写的一些 mock 函数，请勿修改

    /// <summary>
    /// 加载配置文件
    /// </summary>
    /// <returns>文件列表</returns>
    public async Task<string[]> LoadConfig()
    {
        Debug.Log("load config start");
        await Task.Delay(1000);
        if (Random.value > 0.01f)
        {
            Debug.Log("load config success");
            string[] files = new string[100];
            for (int i = 0; i < 100; i++)
            {
                files[i] = $"file-{i}";
            }

            return files;
        }
        else
        {
            Debug.Log("load config failed");
            throw new System.Exception("Load config failed");
        }
    }

    /// <summary>
    /// 加载文件
    /// </summary>
    /// <param name="file">文件名</param>
    /// <returns></returns>
    public async Task LoadFile(string file)
    {
        Debug.Log($"load file start: {file}");
        await Task.Delay(Random.Range(1000, 5000));
        if (Random.value > 0.01f)
        {
            Debug.Log($"load file success: {file}");
        }
        else
        {
            Debug.Log($"load file failed: {file}");
            throw new System.Exception($"Load file failed: {file}");
        }
    }

    /// <summary>
    /// 初始化系统
    /// </summary>
    /// <returns></returns>
    public async Task InitSystem()
    {
        Debug.Log("init system start");
        await Task.Delay(1000);
        Debug.Log("init system success");
    }

    // #endregion
}