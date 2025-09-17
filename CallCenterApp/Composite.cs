using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenterApp
{
  public interface ICallComponent
  {
        List<Call> GetCalls();
        void Add(ICallComponent component);
        void Remove(ICallComponent component);

  }
    
    public class IndividualCall : ICallComponent
    {
            private Call _call;
            public IndividualCall(Call call)
            {
                _call = call;
            }
            public List<Call> GetCalls()
            {
                return new List<Call> { _call };
            }
            public void Add(ICallComponent component)
            {
            throw new InvalidOperationException("Cannot add to individual call");           
            }
            public void Remove(ICallComponent component)
            {
            throw new InvalidOperationException("Cannot remove to individual call");
            }
    }

    public class CallGroup : ICallComponent
    {
            private List<ICallComponent> _components = new List<ICallComponent>();
        public string GroupName { get; set; }
        public CallGroup(string groupName)
        {
            GroupName = groupName;
        }
        public List<Call> GetCalls()
            {
                List<Call> calls = new List<Call>();
                foreach (var component in _components)
                {
                    calls.AddRange(component.GetCalls());
                }
                return calls;
            }
            public void Add(ICallComponent component)
            {
                _components.Add(component);
            }
            public void Remove(ICallComponent component)
            {
                _components.Remove(component);
            }
    }
}
