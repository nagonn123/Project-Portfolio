#include <iostream>
#include <vector>
#include <unordered_map>
#include <algorithm>
using namespace std;


class Edge
{
public:

    int conTo;
    int edgeWeight;


    Edge(int inTo, int inWeight)
    {
        conTo = inTo;
        edgeWeight = inWeight;
    }
};

int HeaviestPath(int N, const unordered_multimap<int, Edge*> & tree)
{
    vector<int> nBest(N + 1, 0);
    int best = 0;
    
    //checks every node starting from largest to smallest
    for (int i = N; i > 0; --i)
    {
        int bestChild1 = 0;
        int bestChild2 = 0;

        //check the children/parent nodes to the current node
        auto x = tree.equal_range(i).first;
        while (x != tree.equal_range(i).second)
        {
           
            // if the current node is not going to traverse to a leaf node
            // and the child node has a bigger value
            // then check the weights of edges and adjust the
            // first/second best child edge weight connections if necessary
            if (x->second != NULL && x->first < x->second->conTo)
            {
                auto y = tree.find(x->second->conTo);
                
                int weight = nBest.at(x->second->conTo) + x->second->edgeWeight;

                if (weight > bestChild1)
                {
                    bestChild2 = bestChild1;
                    bestChild1 = weight;
                }
                else if (weight > bestChild2)
                {
                    bestChild2 = weight;
                }
            }
            
            ++x;
        }
        //adjusts best path to node
        nBest.at(i) = bestChild1;
        //best path to node and connected through node
        best = max(best, bestChild1 + bestChild2);
    }

    return best;
}

int main()
{
    unordered_multimap<int, Edge*> tree;
    

    int N;
    int from, to, weight;
    cin >> N;


    for (int i = 1; i <= N; ++i)
    {
        tree.insert({ i, NULL });
    }

    for (int i = 1; i < N; ++i)
    {
        cin >> from;
        cin >> to;
        cin >> weight;

        Edge* edgeOne = new Edge(to, weight);
        Edge* edgeTwo = new Edge(from, weight);

        if (tree.find(from)->second == NULL)
        {
            tree.find(from)->second = edgeOne;
        }
        else {
            tree.insert({ from,edgeOne });
        }
        if (tree.find(to)->second == NULL)
        {
            tree.find(to)->second = edgeTwo;
        }
        else
        {
            tree.insert({ to,edgeTwo });
        }

    }

    int x = HeaviestPath(N, tree);
    cout << x << endl;




    //please no memory leaks
    for (auto& it : tree)
    {
        delete it.second;
    }

    return 0;
}





