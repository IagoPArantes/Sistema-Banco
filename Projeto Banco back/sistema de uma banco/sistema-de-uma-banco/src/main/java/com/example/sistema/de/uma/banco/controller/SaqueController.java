package com.example.sistema.de.uma.banco.controller;

import com.example.sistema.de.uma.banco.dto.SaqueDto;
import com.example.sistema.de.uma.banco.service.SaqueService;

import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

@RestController
@RequestMapping("/conta")
public class SaqueController {

    @Autowired
    private SaqueService saqueService;

    @PostMapping("/saque")
    public ResponseEntity<?> sacar(
            @RequestBody SaqueDto dto
    ) {

        try {

            saqueService.sacar(dto);

            return ResponseEntity.ok(
                    "Saque realizado!"
            );

        } catch (Exception e) {

            return ResponseEntity.badRequest()
                    .body(e.getMessage());
        }
    }
}