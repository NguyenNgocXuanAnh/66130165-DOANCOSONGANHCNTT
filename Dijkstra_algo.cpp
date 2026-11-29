#include<bits/stdc++.h> //thu vien tong hop
#define N 100
using namespace std; 
vector<vector<pair<int,int>>>g;
int n, m, u, v;
int vet[N], min_dis[N];
void nhap();
void dijkstra_algo();
int main(){
	freopen("input.txt","r",stdin);
	freopen("output.txt","w",stdout);
	nhap();
	dijkstra_algo();
	return 0;
}
void nhap(){
	scanf("%d %d %d %d", &n, &m, &u, &v); 
	g.resize(n+100, vector<pair<int,int>>());//chinh kich thuoc vector, voi moi phan tu con la 1 vector rong
	int ut, vt, w;
	for(int i=0; i<m; i++){
		scanf ("%d %d %d", &ut, &vt, &w);
		g[ut].push_back({vt, w});
		g[vt].push_back({ut, w});
	}
}
void dijkstra_algo(){
	for (int i=1; i<=n; i++){
		min_dis[i]=1e9;
		vet[i]=i;  
	}
	min_dis[1]=0;
	priority_queue <pair<int,int>, vector<pair<int,int>>, greater<pair<int,int>>> min_pq;
	min_pq.push({0,u});
	while (!(min_pq.empty()))//lap den khi mang rong (empty:rong)
	{
		pair<int,int> temp = min_pq.top();
		min_pq.pop();
		int u = temp.second;//dinh
		int d = temp.first;//trong so canh
		for(int i=0; i<g[u].size(); i++){
			int v = g[u][i].first;//dinh
			int w = g[u][i].second;//trong so canh
			if (min_dis[v]>d+w){
				min_pq.push({d+w,v});
				min_dis[v]=d+w;
				vet[v]=u;
			}
		}
	}
	vector<int> truyvet;
	int start = v;
	while (start != u){
		truyvet.push_back(start);
		start = vet[start];
	}
	truyvet.push_back(u);//lay them dinh 1
	reverse(truyvet.begin(), truyvet.end());//dao lai
	printf("%d\n",min_dis[v]);
	for (int i=0; i<(int)truyvet.size(); i++){
		printf("%d\t", truyvet[i]);
	}
}
