using System;
using System.Collections.Generic;

//  イベントデータ
[Serializable]
public class EventData
{
    public string eventName;                //  イベント名
    public List<EventCommand> commands;     //  コマンド群
}

//  コマンドデータ
[Serializable]
public class EventCommand
{
    public string command;  //  コマンド名
    public string value1;   //  引数1
    public string value2;   //  引数2
}
