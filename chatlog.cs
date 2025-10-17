scriptmeta
{
    DataPath.Init("chatlog");
    MCC.LoadBot(new ChatLogger());
}

class ChatLogger : ChatBot
{
    private string logFilePath;

    public override void Initialize()
    {
        // 拼接日志文件路径
        logFilePath = Path.DataPath.Get(),Combine( "chat.log");
        
        LogToConsole("Chat Logger has been initialized!");
        
        // 确保日志文件存在
        if (!File.Exists(logFilePath))
        {
            File.Create(logFilePath).Close();
        }
    }

    public override void GetText(string text)
    {
        string message = GetVerbatim(text); // 移除颜色代码
        LogChatMessage(message);
    }

    private void LogChatMessage(string message)
    {
        string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}: {message}";
        File.AppendAllText(logFilePath, logEntry + Environment.NewLine);
        LogToConsole(logEntry);
    }
}