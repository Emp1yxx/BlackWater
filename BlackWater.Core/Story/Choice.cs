using System.Threading.Channels;

namespace BlackWater.Core.Story;

public class Choice
{
    public string Text { get; set;}
    public string RequiresItem { get; set; }
    public string RequiresFlag { get; set; }
    public string HiddenIfFlag { get; set; }
    public CheckInfo Check { get; set; }
    public Outcome OnSuccess { get; set; }
    public Outcome OnFail { get; set; }
    

    public Choice()
    {

    }
    public Choice(string text, string requiresItem, string requiresFlag, string hiddenIfFlag,
                    CheckInfo check, Outcome onSuccess, Outcome onFail)
    {
        Text = text;
        RequiresItem = requiresItem;
        RequiresFlag = requiresFlag;
        HiddenIfFlag = hiddenIfFlag;
        Check = check;
        OnSuccess = onSuccess;
        OnFail = onFail;
    }


}
