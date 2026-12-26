public enum QuestState
{
    NotAccepted,
    Accepted,
    Completed
}

public sealed class SideQuest
{
    public QuestState State { get; private set; } = QuestState.NotAccepted;

    public void Accept()
    {
        if (State == QuestState.NotAccepted)
        {
            State = QuestState.Accepted;
        }
    }

    public void Complete(int guardiansRemaining)
    {
        if (State == QuestState.Accepted && guardiansRemaining == 0)
        {
            State = QuestState.Completed;
        }
    }
}
