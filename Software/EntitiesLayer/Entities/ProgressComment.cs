namespace EntitiesLayer
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;


    public partial class ProgressComment
    {
        public int Id { get; set; }

        public int AssigneeTaskId { get; set; }

        public int AssigneeTeamMemberUserId { get; set; }

        public int AssigneeTeamMemberProjectId { get; set; }

        [Required]
        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime Date { get; set; }

        public virtual Assignee Assignee { get; set; }
    }
}
