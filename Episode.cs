using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ1
{
    internal class Episode
    {
        int viewerCount;
        double scoreSum;
        double maxScore;
        public Episode() {
            this.viewerCount = 0;
            this.scoreSum = 0;
        }
        public Episode(int viewerCount, double scoreSum, double maxScore)
        {
            this.viewerCount = viewerCount;
            this.scoreSum = scoreSum;
            this.maxScore = maxScore;
        }
        
        public double GetMaxScore()
        {
            return maxScore;
        }
        public double GetViewerCount()
        {
            return viewerCount;
        }
        public double GetAverageScore()
        {
            return maxScore/(float)viewerCount;
        }
        public void AddView(double randomScore)
        {
            this.scoreSum += randomScore;
            viewerCount++;
            if(this.maxScore < randomScore)
            {
                this.maxScore = randomScore;
            }
        }
    }
}
