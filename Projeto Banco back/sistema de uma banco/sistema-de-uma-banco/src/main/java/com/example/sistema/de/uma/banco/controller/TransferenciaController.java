package com.example.sistema.de.uma.banco.controller;

import com.example.sistema.de.uma.banco.dto.TransferenciaDto;
import com.example.sistema.de.uma.banco.service.TransferenciaService;

import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

@RestController
@RequestMapping("/transferencia")
public class TransferenciaController {

    @Autowired
    private TransferenciaService transferenciaService;

    @PostMapping
    public ResponseEntity<?> transferir(
            @RequestBody TransferenciaDto dto
    ) {

        try {

            transferenciaService.transferir(dto);

            return ResponseEntity.ok(
                    "Transferência realizada!"
            );

        } catch (Exception e) {

            return ResponseEntity.badRequest()
                    .body(e.getMessage());
        }
    }
}