
public FootballKickSystem kickSystem;

public void SmartPassButton()
{
    if (kickSystem != null)
        kickSystem.SmartPass();
}

public void AimShotButton()
{
    if (kickSystem != null)
        kickSystem.ShootAtGoal();
}
