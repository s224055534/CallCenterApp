using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenterApp
{
    public interface IIterator<T>
    {
        bool HasNext();
        T Next();
        T Current();
        void Remove();
    }

    public class CallLogIterator : IIterator<Call>
    {
        private List<Call> _calls;
        private int _position = 0;
        public CallLogIterator(List<Call> calls)
        {
            _calls = calls;
        }
        public bool HasNext()
        {
            return _position < _calls.Count;
        }
        public Call Next()
        {
            if (!HasNext())
                throw new InvalidOperationException("No more elements");
            _position++;
            return Current();
        }
        public Call Current()
        {
            if (_position < 0 || _position >= _calls.Count)
                throw new InvalidOperationException("Invalid position");
            return _calls[_position];
        }
        public void Remove()
        {
            if (_position < 0 || _position >= _calls.Count)
                throw new InvalidOperationException("Invalid position");
            _calls.RemoveAt(_position);
            Current();

        }
    }

    public class CallCollection
    {
        private List<Call> _calls = new List<Call>();
        public void AddCall(Call call)
        {
            _calls.Add(call);
        }
        public void RemoveCall(Call call)
        {
            _calls.Remove(call);
        }
        public IIterator<Call> CreateIterator()
        {
            return new CallLogIterator(_calls);
        }
        public IIterator<Call> GetIterator()
        {
            return new CallLogIterator(_calls);
        }

        public List<Call> SearchCalls(string search)
        {
            return _calls.Where(c=> c.StudentName.Contains(search) || c.TechnicianName.Contains(search) || c.CallTime.ToString().Contains(search)).ToList();
        }

        public IEnumerator<Call> GetEnumerator()
        {
            return _calls.GetEnumerator();
        }
    }
}
