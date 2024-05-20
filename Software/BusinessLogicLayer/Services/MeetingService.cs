using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Services {
    public class MeetingService {
        public int AddMeeting(Meeting meeting) {
            using (var meetingRepository = new MeetingRepository()) 
            {
                return meetingRepository.Add(meeting);
            }
        }

        public List<Meeting> GetScheaduledMeetingsByProjectId(int projectId) {
            using (var meetingRepository = new MeetingRepository()) 
            {
                return meetingRepository.GetScheaduledMeetingsByProjectId(projectId).ToList();
            }
        }

        public List<Meeting> GetFinishedMeetingsByProjectId(int projectId) {
            using (var meetingRepository = new MeetingRepository()) 
            {
                return meetingRepository.GetFinishedMeetingsByProjectId(projectId).ToList();
            }
        }

        public int RemoveMeeting(Meeting selectedMeeting) {
            using (var meetingRepository = new MeetingRepository()) 
            {
                return meetingRepository.Remove(selectedMeeting);
            }
        }

        public int UpdateMeeting(Meeting updateMeeting) {
            using (var meetingRepository = new MeetingRepository()) 
            {
                return meetingRepository.Update(updateMeeting);
            }
        }

        public List<Meeting> GetAllIncomingMeetingsByUserId(int userId) {
            using (var meetingRepository = new MeetingRepository())
            {
               return meetingRepository.GetAllIncomingMeetingsByUserId(userId).ToList();
            }
        }
    }
}
