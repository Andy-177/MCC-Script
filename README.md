# MCC-Script
## 1.0.0 New ScriptMeta Format
```
XML:
<ScriptMeta>
<using>xxx.xxx</using>
<dll>xxx.dll</dll>
<scr>MCC.LoadBot(new ChatBot());</scr>
</ScriptMeta>

C#:
scriptmeta
{
using xxx.xxx;
dll xxx.dll;
MCC.LoadBot(new ChatBot());
}

JS:
scriptmeta {
using xxx.xxx;
dll xxx.dll;
MCC.LoadBot(new ChatBot());
}
```
You can edit script to make it can use the vnilla
## 1.1.0 Add DataPath
it can help you creat and manager your data folder of script
In Meta
```
DataPath.Init("Your script name");
```
In your code,you can use DataPath.Get() get your data folder of script
