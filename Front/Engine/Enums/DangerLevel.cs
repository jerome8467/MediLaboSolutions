namespace Front.Engine.Enums
{

    /// <summary>
    /// Diabetes risk level of a patient, sent as a number by Factory (0 = None, 1 = Borderline, 2 = InDanger, 3 = EarlyOnset).
    /// </summary>
    public enum DangerLevel
    {
        None = 0,
        Borderline = 1,
        InDanger = 2,
        EarlyOnset = 3
    }
}