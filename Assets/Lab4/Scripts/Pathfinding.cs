using System.Collections.Generic;
using UnityEngine;

public class Pathfinding
{
    readonly GridMap map;
    readonly int[] heap, index, parent, cost, priority, order;
    readonly int[] dx = {1,-1,0,0}, dy = {0,0,1,-1};
    int count, serial;
    public Pathfinding(GridMap map)
    {
        this.map = map;
        int n = checked(map.width * map.height);
        heap = new int[n];
        index = new int[n];
        parent = new int[n];
        cost = new int[n];
        priority = new int[n];
        order = new int[n];
    }
    bool Less(int a,int b) => priority[a] < priority[b] ||
        (priority[a] == priority[b] && order[a] < order[b]);
    void Put(int i,int v) { heap[i]=v; index[v]=i; }
    void Raise(int v)
    {
        int i=index[v];
        if(i<0) { i=count++; order[v]=serial++; }
        while(i>0 && Less(v,heap[(i-1)/2]))
        {
            Put(i,heap[(i-1)/2]);
            i=(i-1)/2;
        }
        Put(i,v);
    }
    int Pop()
    {
        int v=heap[0], last=heap[--count], i=0;
        index[v]=-2;
        if(count==0) return v;
        while(2*i+1<count)
        {
            int j=2*i+1;
            if(j+1<count && Less(heap[j+1],heap[j])) j++;
            if(!Less(heap[j],last)) break;
            Put(i,heap[j]);
            i=j;
        }
        Put(i,last);
        return v;
    }
    public List<Vector2Int> FindPathAStar(Vector2Int start,Vector2Int goal,out int checkedNodes)
        => Search(start,goal,true,out checkedNodes);
    public List<Vector2Int> FindPathDijkstra(Vector2Int start,Vector2Int goal,out int checkedNodes)
        => Search(start,goal,false,out checkedNodes);
    List<Vector2Int> Search(Vector2Int a,Vector2Int b,bool heuristic,out int visited)
    {
        visited=0;
        if(!map.IsWalkable(a.x,a.y)||!map.IsWalkable(b.x,b.y)) return null;
        int w=map.width, s=a.y*w+a.x, t=b.y*w+b.x;
        count=serial=0;
        // -1 unseen, -2 settled, otherwise position in heap
        for(int i=0;i<index.Length;i++) index[i]=-1;
        cost[s]=priority[s]=0;
        parent[s]=-1;
        Raise(s);
        while(count>0)
        {
            int v=Pop();
            visited++;
            if(v==t)
            {
                var path=new List<Vector2Int>(cost[v]+1);
                for(;v>=0;v=parent[v]) path.Add(new Vector2Int(v%w,v/w));
                path.Reverse();
                return path;
            }
            for(int d=0;d<4;d++)
            {
                int x=v%w+dx[d], y=v/w+dy[d];
                if(!map.IsWalkable(x,y)) continue;
                int u=y*w+x, g=cost[v]+1;
                if(index[u]==-2 || (index[u]>=0 && cost[u]<=g)) continue;
                parent[u]=v;
                cost[u]=g;
                priority[u]=g+(heuristic ? Mathf.Abs(x-b.x)+Mathf.Abs(y-b.y) : 0);
                Raise(u);
            }
        }
        return null;
    }
}
