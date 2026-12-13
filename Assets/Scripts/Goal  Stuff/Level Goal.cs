using UnityEngine;

public class LevelGoals : MonoBehaviour
{
    public GoalChip clearTarget;
    public GoalChip saveBalls;
    public GoalChip noPurchases;
    public int ballsToSave = 20;
    public float earnStagger = .3f;
    public float pitchStep = .12f;

    bool bought;

    public int Stars =>
        (clearTarget.Earned ? 1 : 0) + (saveBalls.Earned ? 1 : 0) + (noPurchases.Earned ? 1 : 0);

    public void OnPurchase()
    {
        if (bought) return;
        bought = true;
        noPurchases.Fail();
    }

    public void OnClear(int ballsSaved)
    {
        int step = 0;
        clearTarget.Earn(0f, 1f);
        step++;
        if (ballsSaved >= ballsToSave)
        {
            saveBalls.Earn(earnStagger * step, 1f + pitchStep * step);
            step++;
        }
        else saveBalls.Fail();
        if (!bought) noPurchases.Earn(earnStagger * step, 1f + pitchStep * step);
    }

    public void OnFail()
    {
        clearTarget.Fail();
        saveBalls.Fail();
    }

    public void ResetGoals()
    {
        bought = false;
        clearTarget.ResetChip();
        saveBalls.ResetChip();
        noPurchases.ResetChip();
    }
}
