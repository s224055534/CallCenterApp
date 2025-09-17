using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CallCenterApp
{
    //STATE PATTERN
    public class Call
    {
        public ICallState State { get; set; }
        public int Duration { get; set; }
        public int HoldDuration { get; set; }
        public string StudentName { get; set; }
        public string TechnicianName { get; set; }
        public DateTime CallTime { get; set; }

        public Call()
        {
            State = new DisconnectedState();
            CallTime = DateTime.Now;
        }

        public void MakeCall()
        {
            State = new OnCallState();   
        }
        public void HoldCall()
        {
            State = new OnHoldState();
        }
        public void DisconnectCall()
        {
            State = new DisconnectedState();
        }
        public void ResumeCall()
        {
            State = new OnCallState();
        }
        public void Speak()
        {
            State.Speak(this);
        }
    }

    public interface ICallState
    {
        void Speak(Call call);
        void RecordDuration(Call call);
        string GetStateName();
    }

    public class OnCallState : ICallState
    {
        public void Speak(Call call)
        {
            MessageBox.Show("In call Speaking...");
        }
        public void RecordDuration(Call call)
        {
            call.Duration++;
        }
        public string GetStateName()=> "On Call";
    }
    public class OnHoldState : ICallState
    {
        public void Speak(Call call)
        {
            MessageBox.Show("Cannot Speak while On Hold...");
        }
        public void RecordDuration(Call call)
        {
            call.HoldDuration++;
        }
        public string GetStateName() => "On Hold";
    }
    public class DisconnectedState : ICallState
    {
        public void Speak(Call call)
        {
            MessageBox.Show("Call Hung Up. Cannot Speak...");
        }
        public void RecordDuration(Call call)
        {
            
        }
        public string GetStateName() => "Hanged Up";
    }

}
