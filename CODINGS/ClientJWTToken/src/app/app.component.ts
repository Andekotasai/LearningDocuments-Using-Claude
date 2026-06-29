import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { AppSericeService } from './app-serice.service';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss'
})
export class AppComponent {
  title = 'ClientJWTToken';

  /**
   *
   */
  constructor(private service:AppSericeService) {
   
    
  }
  sendDetails(){
    this.service.SendData().subscribe({
      next:(res:any)=>{
        console.log(res);
      }
    })
   }

   GetWeather(){
    this.service.GetWeatherData().subscribe({
      next:(res:any)=>console.log(res)
    })
   }
}
