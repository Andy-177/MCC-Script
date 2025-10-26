//MCCScript 1.0
//using System;
//using System.IO;
//using MinecraftClient.Scripting;

DataPath.Init("chatlog");
MCC.LoadBot(new ChatLogger());

//MCCScript Extensions
class ChatLogger : ChatBot
{
    private string logFilePath;

    public override void Initialize()
    {
        try
        {
            // 确保数据目录存在
            string dataDir = DataPath.Get();
            if (!Directory.Exists(dataDir))
                Directory.CreateDirectory(dataDir);
            
            // 拼接日志文件路径
            logFilePath = Path.Combine(dataDir, "chat.log");
            
            // 确保日志文件存在
            if (!File.Exists(logFilePath))
                File.Create(logFilePath).Close();
            
            LogToConsole("Chat Logger 已初始化，日志文件路径: " + logFilePath);
        }
        catch (Exception ex)
        {
            LogToConsole($"初始化失败: {ex.Message}");
        }
    }

    public override void GetText(string text)
    {
        string message = GetVerbatim(text);
        string sender = "";
        string content = "";

        // 区分消息类型
        if (IsChatMessage(text, ref content, ref sender))
            LogChatMessage($"[公共聊天] {sender}: {content}");
        else if (IsPrivateMessage(text, ref content, ref sender))
            LogChatMessage($"[私聊] {sender}: {content}");
        else
            LogChatMessage($"[系统] {message}");
    }

    private void LogChatMessage(string message)
    {
        try
        {
            string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {message}";
            File.AppendAllText(logFilePath, logEntry + Environment.NewLine);
            LogToConsole(logEntry);
        }
        catch (Exception ex)
        {
            LogToConsole($"日志写入失败: {ex.Message}");
        }
    }
}