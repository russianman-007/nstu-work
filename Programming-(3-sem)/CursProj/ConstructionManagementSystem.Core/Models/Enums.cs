namespace ConstructionManagementSystem.Models
{
    public enum ObjectType
    {
        ResidentialBuilding,
        Hospital,
        School,
        Bridge,
        Road
    }

    public enum Position
    {
        Engineer,
        Technologist,
        Technician,
        Foreman,
        Master,
        SiteManager,
        DepartmentHead
    }

    public enum WorkerSpecialty
    {
        Mason,
        ConcreteWorker,
        Finisher,
        Welder,
        Electrician,
        Driver,
        Mechanic
    }

    public enum EquipmentType
    {
        Crane,
        Excavator,
        Bulldozer,
        PileDriver,
        Truck,
        DumpTruck,
        ConcreteMixer
    }

    public enum WorkType
    {
        Foundation,
        Brickwork,
        Plumbing,
        Electrical,
        Finishing,
        Roadwork
    }

    public enum WorkStatus
    {
        Planned,
        InProgress,
        Completed,
        Delayed
    }
}