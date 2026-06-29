import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { inject, Injectable, Type } from '@angular/core';
import {  forkJoin } from 'rxjs';


type userdetails={
  userName:string,
  password:string
}

// interface userdetails{
//   userName:string,
//   password:string
// }

@Injectable({
  providedIn: 'root'
})

export class AppSericeService {

  // constructor(private http:HttpClient) { }
http=inject(HttpClient)
 details:userdetails={
  userName:"Kotasai",
  password:"Bmech@9848"
 }
 Head=new HttpHeaders().set("Sai","This is Myname")
payload=new HttpParams().set("UserName","Kotasai").set("Password","Bmech@9848")
  SendData():any{
    // return this.http.post("https://localhost:7074/api/Login/Login",this.details,{withCredentials:true})
    //With Credentials Interceptor will take care
    return this.http.post("https://localhost:7074/api/Login/Login",this.details)

// return this.http.get("https://localhost:7074/api/Login/Login",{params:this.payload})
  }
  GetWeatherData():any{
    // return this.http.get("https://localhost:7074/WeatherForecast",{withCredentials:true})
    //With Credentials Interceptor will take care
    // return this.http.get("https://localhost:7074/WeatherForecast",{headers:this.Head})
    // return this.http.get("https://localhost:7074/details",{params:this.payload})

    return forkJoin([
       this.http.get("https://localhost:7074/WeatherForecast",{headers:this.Head}),
      this.http.get("https://localhost:7074/details",{params:this.payload})
    ]);
  }
}
