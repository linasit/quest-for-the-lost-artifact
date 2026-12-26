public enum QuestState
{
    NotAccepted,
    Accepted,
    Completed
}

public sealed class QuestSystem
{
    public QuestState MainQuest { get; private set; } = QuestState.NotAccepted;
    public QuestState SideQuest { get; private set; } = QuestState.NotAccepted;
    public QuestState TreasureQuest { get; private set; } = QuestState.NotAccepted;

    public void AcceptMainQuest()
    {
        if (MainQuest == QuestState.NotAccepted)
        {
            MainQuest = QuestState.Accepted;
        }
    }

    public void CompleteMainQuest()
    {
        if (MainQuest == QuestState.Accepted)
        {
            MainQuest = QuestState.Completed;
        }
    }

    public void AcceptSideQuest()
    {
        if (SideQuest == QuestState.NotAccepted)
        {
            SideQuest = QuestState.Accepted;
        }
    }

    public void CompleteSideQuest()
    {
        if (SideQuest == QuestState.Accepted)
        {
            SideQuest = QuestState.Completed;
        }
    }

    public void AcceptTreasureQuest()
    {
        if (TreasureQuest == QuestState.NotAccepted)
        {
            TreasureQuest = QuestState.Accepted;
        }
    }

    public void CompleteTreasureQuest()
    {
        if (TreasureQuest == QuestState.Accepted)
        {
            TreasureQuest = QuestState.Completed;
        }
    }

    public void Restore(QuestState mainQuest, QuestState sideQuest, QuestState treasureQuest)
    {
        MainQuest = mainQuest;
        SideQuest = sideQuest;
        TreasureQuest = treasureQuest;
    }
}
