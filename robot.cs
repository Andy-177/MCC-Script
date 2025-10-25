<ScriptMeta>
    <using>System</using>
    <using>System.IO</using>
    <using>MinecraftClient.CommandHandler</using>
    <scr>MCC.LoadBot(new RobotCommandBot());</scr>
</ScriptMeta>


public class RobotCommandBot : ChatBot
{
    private StringWriter consoleOutputCapture;
    private TextWriter originalConsoleOut;

    public override void Initialize()
    {
        LogToConsole("Robot Command Bot 已初始化，将响应带有 robot:: 的命令");
    }

    public override void GetText(string text)
    {
        string message = "";
        string username = "";
        text = GetVerbatim(text);

        // 检测是否为公共聊天消息
        if (IsChatMessage(text, ref message, ref username))
        {
            if (message.StartsWith("robot::"))
            {
                string command = message.Substring("robot::".Length).Trim();
                if (!string.IsNullOrEmpty(command))
                {
                    LogToConsole($"收到来自 {username} 的命令: {command}");
                    
                    // 捕获控制台输出
                    string commandOutput = CaptureCommandOutput(command);
                    
                    // 发送捕获到的输出内容
                    if (!string.IsNullOrEmpty(commandOutput))
                    {
                        // 按行分割输出，避免消息过长
                        string[] lines = commandOutput.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                        foreach (string line in lines)
                        {
                            // 移除可能的控制字符，确保干净输出
                            string cleanLine = line.Trim();
                            if (!string.IsNullOrEmpty(cleanLine))
                            {
                                SendText(cleanLine);
                            }
                        }
                    }
                    else
                    {
                        SendText($"命令 {command} 执行成功，但无输出");
                    }
                }
            }
        }
    }

    // 捕获命令执行时的控制台输出
    private string CaptureCommandOutput(string command)
    {
        try
        {
            // 保存原始控制台输出流
            originalConsoleOut = Console.Out;
            
            // 创建字符串写入器用于捕获输出
            consoleOutputCapture = new StringWriter();
            Console.SetOut(consoleOutputCapture);

            // 执行命令（会输出到控制台，现在被我们捕获）
            CmdResult result = new CmdResult();
            PerformInternalCommand(command, ref result);

            // 刷新并获取捕获的内容
            consoleOutputCapture.Flush();
            string output = consoleOutputCapture.ToString();

            return output;
        }
        finally
        {
            // 恢复原始控制台输出流
            if (originalConsoleOut != null)
                Console.SetOut(originalConsoleOut);
            
            // 释放资源
            consoleOutputCapture?.Dispose();
        }
    }
}