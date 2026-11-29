#include<bits/stdc++.h> //thu vien tong hop
#define N 100
using namespace std; 
vector<vector<pair<int,int>>>g;
int n, m;
int v[N], min_dis[N];
void nhap();
void dijkstra_algo();
int main(){
	freopen("input.txt","r",stdin);
	freopen("output.txt","w",stdout);
	nhap();
	
	return 0;
}
void nhap(){
	scanf("%d",&n);
	scanf("%d",&m);
	g.resize(n+100, vector<pair<int,int>>());//chinh kich thuoc vector, voi moi phan tu con la 1 vector rong
	int u, v, w;
	for(int i=0; i<m; i++){
		scanf ("%d %d %d", &u, &v, &w);
		g[u].push_back({v, w});
		g[v].push_back({u, w});
	}
}
void dijkstra_algo(){
	for (int i=1; i<=n; i++){
		min_dis[i]=1e9;
	}
	priority_queue <pair<int,int>, vector<pair<int,int>>, greater<pair<int,int>>> min_pq;
	min_pq.push({0,1});
	while (!min_pq.empty())//lap den khi mang rong (empty:rong)
	{
		pair<int,int> temp = min_pq.top();
		min_pq.pop();
		int d = temp.second;//trong so canh
		int u = temp.first;//dinh
		for(int i=0; i<g[u].size(); i++){
			int v = g[u][i].first;//dinh
			int w = g[u][i].second;//trong so canh
			if (min_dis[v]>d+w){
				min_pq.push({d+w,v});
				min_dis[v]=d+w;
			}
		}
	}
}
