import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Ticket } from '../models/ticket.model';
import { TicketService } from '../services/ticket.service';
import { StatusFormatPipe } from '../pipes/status-format.pipe';

@Component({
  selector: 'app-tickets',
  standalone: true,
  imports: [CommonModule,StatusFormatPipe],
  templateUrl: './tickets.component.html',
  styleUrl: './tickets.component.css'
})
export class TicketsComponent implements OnInit {

  tickets: Ticket[] = [];
  isLoading = true;
  errorMessage = '';

  constructor(private ticketService: TicketService) {}

  ngOnInit(): void {
    this.ticketService.getTickets().subscribe({
      next: (data) => {
        this.tickets = data;
        this.isLoading = false;
      },
      error: (error) => {
        console.error(error);
        this.errorMessage = 'Failed to load tickets';
        this.isLoading = false;
      }
    });
  }
}
