#include <iostream>
#include <vector>
#include <algorithm>
using namespace std;


//find the lightest path to a verice in a graph

class Edge
{
public:

    long int conFrom;
    long int edgeWeight;


    Edge(int inTo, int inWeight)
    {
        conFrom = inTo;
        edgeWeight = inWeight;
    }
};

long int LightestPath(vector<vector<Edge>>& graph, long int numVertice, long int numEdges)
{
    vector<long int> table(numVertice + 1, 10000001);
    table[1] = 0;

    for (int to = 2; to <= numVertice; ++to)
    {
        
        long int weightFromtable = 0;
        long int weightFromEdge = 0;
        long int totalWeight = 10000001;
        
        for (size_t from = 0; from < graph[to].size(); ++from)
        {   
            //check the weight of table for nodes that connect to TO
            //if smaller, set that as the new min, and make weightFromEdge = the conn to TO
            long int curCheck = table[graph[to][from].conFrom] + graph[to][from].edgeWeight;
            if (curCheck < totalWeight)
            {
               
                weightFromtable = table[graph[to][from].conFrom];
                weightFromEdge = graph[to][from].edgeWeight;
                totalWeight = weightFromtable + weightFromEdge;

            }
        }
        table[to] = totalWeight;

    }

    return table[numVertice];
}


int main()
{
    std::ios_base::sync_with_stdio(false);
    std::cin.tie(nullptr);
    
    long int numVertice, numEdges;
    cin >> numVertice;
    cin >> numEdges;
    vector<vector<Edge>> graph(numVertice + 1);
    long int u, v, l;
    for (long int i = 0; i < numEdges; ++i)
    {
        cin >> u;
        cin >> v;
        cin >> l;
        graph[v].push_back({ u,l });
    }

    long int result = LightestPath(graph, numVertice, numEdges);
    cout << result << endl;

    return 0;
}




