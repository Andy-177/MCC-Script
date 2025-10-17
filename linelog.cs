scriptmeta
{
    DataPath.Init("linelog");
    MCC.LoadBot(new PlayerTimeLogger());
}

class PlayerTimeLogger : ChatBot
{
    // 存储玩家加入时间的字典
    private Dictionary<string, DateTime> playerJoinTimes = new Dictionary<string, DateTime>();
    private HashSet<string> trackedPlayers = new HashSet<string>(); // 要跟踪的玩家集合
    private string configFilePath; // 配置文件路径
    private string logFilePath; // 日志文件路径

    // 脚本首次初始化时调用
    public override void Initialize()
    {
        // 正确拼接路径（在Initialize中初始化，确保DataPath已就绪）
        configFilePath = Path.Combine(DataPath.Get(), "players.cfg");
        logFilePath = Path.Combine(DataPath.Get(), "line.log");

        LogToConsole("Player Time Logger has been initialized!");

        // 从配置文件加载跟踪的玩家
        LoadTrackedPlayers();
    }

    // 从配置文件加载跟踪的玩家
    private void LoadTrackedPlayers()
    {
        // 检查配置文件是否存在
        if (!File.Exists(configFilePath))
        {
            // 如果不存在则创建空配置文件
            File.WriteAllText(configFilePath, "");
            LogToConsole($"配置文件 {configFilePath} 已创建。文件为空，将跟踪所有玩家。");
        }

        try
        {
            // 读取配置文件并加载跟踪的玩家
            string[] trackedPlayerNames = File.ReadAllLines(configFilePath);
            foreach (string playerName in trackedPlayerNames)
            {
                trackedPlayers.Add(playerName.Trim());
            }

            if (trackedPlayers.Count == 0)
            {
                LogToConsole("配置文件中未指定玩家，将跟踪所有玩家。");
            }
            else
            {
                LogToConsole($"从 {configFilePath} 加载了 {trackedPlayers.Count} 个跟踪玩家。");
            }
        }
        catch (Exception ex)
        {
            LogToConsole($"从 {configFilePath} 加载跟踪玩家时出错：{ex.Message}");
        }
    }

    // 向控制台和日志文件记录消息
    private void LogMessage(string message)
    {
        LogToConsole(message);
        File.AppendAllText(logFilePath, $"{DateTime.Now}: {message}\n");
    }

    // 当玩家加入游戏时调用
    public override void OnPlayerJoin(Guid uuid, string name)
    {
        DateTime joinTime = DateTime.Now;
        playerJoinTimes[name] = joinTime;

        if (trackedPlayers.Count == 0 || trackedPlayers.Contains(name))
        {
            LogMessage($"玩家 {name} 上线 [{joinTime}]");
        }
    }

    // 当玩家离开游戏时调用
    public override void OnPlayerLeave(Guid uuid, string? name)
    {
        if (name != null)
        {
            DateTime leaveTime = DateTime.Now;

            if (trackedPlayers.Count == 0 || trackedPlayers.Contains(name))
            {
                LogMessage($"玩家 {name} 下线 [{leaveTime}]");
            }
        }
    }
}