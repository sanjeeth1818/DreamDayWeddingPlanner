using System.Collections.Generic;

namespace DreamDayWeddingPlanner.Models.ViewModels
{
    public class PlannerWeddingManagementViewModel
    {
        public PlannerWedding Wedding { get; set; }
        public IEnumerable<PlannerChecklist> Checklists { get; set; }
        public IEnumerable<PlannerGuestList> GuestLists { get; set; }
        public IEnumerable<PlannerTimelineEvent> TimelineEvents { get; set; }
    }
} 