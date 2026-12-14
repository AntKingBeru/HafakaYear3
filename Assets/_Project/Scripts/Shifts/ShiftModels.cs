namespace Hafaka.Shifts
{
    public enum DayPhase { None, Supplier, Prep, CustomerHours, AfterHours, Summary }
    
    public enum InspectorPlan
    {
        None,
        ReplaceRandomCustomer,
        AtClosing
    }
}