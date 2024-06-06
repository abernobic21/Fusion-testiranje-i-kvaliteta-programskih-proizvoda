using DataAccessLayer.EntityRepositoryInterfaces;
using EntitiesLayer;
using System.Collections.Generic;
using System.Linq;

namespace BusinessLogicLayer.Services
{
    public class MeetingService
    {
        private IMeetingRepository _meetingRepository;

        public MeetingService(IMeetingRepository meetingRepository)
        {
            _meetingRepository = meetingRepository;
        }

        public int AddMeeting(Meeting meeting)
        {
            return _meetingRepository.Add(meeting);

        }

        public List<Meeting> GetScheaduledMeetingsByProjectId(int projectId)
        {
            return _meetingRepository.GetScheaduledMeetingsByProjectId(projectId).ToList();
        }

        public List<Meeting> GetFinishedMeetingsByProjectId(int projectId)
        {
            return _meetingRepository.GetFinishedMeetingsByProjectId(projectId).ToList();
        }

        public int RemoveMeeting(Meeting selectedMeeting)
        {
            return _meetingRepository.Remove(selectedMeeting);
        }

        public int UpdateMeeting(Meeting updateMeeting)
        {
            return _meetingRepository.Update(updateMeeting);
        }

        public List<Meeting> GetAllIncomingMeetingsByUserId(int userId)
        {
            return _meetingRepository.GetAllIncomingMeetingsByUserId(userId).ToList();
        }
    }
}
