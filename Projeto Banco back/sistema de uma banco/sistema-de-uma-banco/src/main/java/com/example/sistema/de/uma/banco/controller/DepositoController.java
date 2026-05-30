package com.example.sistema.de.uma.banco.controller;

import com.example.sistema.de.uma.banco.dto.ContaDto;
import com.example.sistema.de.uma.banco.dto.DepositoDto;
import com.example.sistema.de.uma.banco.entity.Conta;
import com.example.sistema.de.uma.banco.entity.Deposito;
import com.example.sistema.de.uma.banco.service.DepositoService;
import jakarta.validation.Valid;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RequestMapping("/deposito")
@RestController
public class DepositoController {

   @Autowired
   private DepositoService depositoService;

    @PostMapping
    public ResponseEntity<DepositoDto> save(@Valid @RequestBody DepositoDto depositoDto) {
        DepositoDto resposta = depositoService.save(depositoDto);
        return ResponseEntity.ok(resposta);
    }
}
