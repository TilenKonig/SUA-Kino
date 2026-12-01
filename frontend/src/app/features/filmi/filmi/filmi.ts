import { DecimalPipe } from '@angular/common';
import { Component, inject } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { RouterLink } from '@angular/router';
import { FilmiService } from '../filmi.service';

@Component({
  imports: [RouterLink, DecimalPipe, MatCardModule, MatChipsModule],
  templateUrl: './filmi.html',
  styleUrl: './filmi.scss',
})
export default class FilmiPage {
  protected readonly filmi = inject(FilmiService).filmi();
}
